using Parca.Domain.Entities;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using System.Collections.Concurrent;

namespace Parca.Infrastructure.Services;

public interface IParcelProcessingService
{
    Task<List<ParcelProcessingResult>> ProcessParcelsAsync(Container container,
        int processingRule,
        CancellationToken cancellationToken);
}

public class ParcelProcessingService(
    IRepository<Container> containerRepository,
    IRepository<ProcessingRule> processingRuleRepository,
    IRepository<Parcel> parcelRepository,
    IRepository<ParcelProcessingResult> processingResultRepository,
    IUnitOfWork unitOfWork)
    : IParcelProcessingService
{
    private static readonly ConcurrentDictionary<int, ProcessingRule> ProcessingRuleCache = new();
    public async Task<List<ParcelProcessingResult>> ProcessParcelsAsync(Container container, int processingRuleId, CancellationToken cancellationToken)
    {
        
        // Validate container
        var containerResult = await ValidateAndAddContainerAsync(container, cancellationToken);
        
        var results = new List<ParcelProcessingResult>();
        
        foreach (var parcel in container.Parcels)
        {
            var result = await ProcessParcelAsync(parcel, processingRuleId, containerResult.Id,cancellationToken);
            results.Add(result);
        }

        return results;
    }

    public async Task<ParcelProcessingResult> ProcessParcelAsync(Parcel parcel, int processingRuleId, int containerId,
        CancellationToken cancellationToken)
    {
        var processingRule = await GetDefaultProcessingRuleAsync(cancellationToken, processingRuleId);
        
        // Determine department based on weight
        var assignedDepartment = DetermineDepartment(parcel.Weight, processingRule.Departments);
        
        // Check if insurance approval is required
        var requiresInsuranceApproval = parcel.Value > processingRule.HighValueThreshold;
        
        var processingNotes = new List<string>();
        
        if (requiresInsuranceApproval)
        {
            processingNotes.Add($"High-value parcel (€{parcel.Value:N2}) requires Insurance department approval");
        }
        
        processingNotes.Add($"Assigned to {assignedDepartment} department based on weight ({parcel.Weight} kg)");
        
        // Create the parcel and save the processing result
        var processingResult = await CreateParcelAndProcessingResultAsync(
            parcel,
            containerId,
            assignedDepartment,
            requiresInsuranceApproval,
            processingNotes,
            cancellationToken);

        return processingResult;
    }

    private async Task<ProcessingRule> GetDefaultProcessingRuleAsync(CancellationToken cancellationToken,
        int processingRuleId) //ProcessingRuleId = 2 is default rule in this case
    {
        // Check cache first
        if (ProcessingRuleCache.TryGetValue(processingRuleId, out var cachedRule))
        {
            return cachedRule;
        }

        // Try to retrieve from database
        var processingRule = await processingRuleRepository.GetAsync(x => x.Id == processingRuleId && x.IsActive,
            [
                x => x.Departments
            ], cancellationToken);

        if (processingRule != null)
        {
            // Cache the rule retrieved from database
            ProcessingRuleCache.TryAdd(processingRuleId, processingRule);
            return processingRule;
        }

        // Return default rule (not cached)
        processingRule = new ProcessingRule
        {
            Name = "Default",
            HighValueThreshold = 1000m,
            IsActive = true,
            Departments = new List<Department>
            {
                new() { Name = "Mail", MinWeight = 0, MaxWeight = 1, IsActive = true },
                new() { Name = "Regular", MinWeight = 1, MaxWeight = 10, IsActive = true },
                new() { Name = "Heavy", MinWeight = 10, MaxWeight = decimal.MaxValue, IsActive = true }
            }
        };
        
        return processingRule;
    }
    
    private async Task<Container> ValidateAndAddContainerAsync(Container container, CancellationToken cancellationToken)
    {
        // Validate container
        if (container is null || container.Parcels.Count == 0)
            throw new ArgumentException("Container or parcels cannot be null or empty");

        var existingContainer = await containerRepository.FirstOrDefaultAsync(
            c => c.ContainerId == container.ContainerId,
            cancellationToken: cancellationToken);

        if (existingContainer == null)
        {
            existingContainer= await containerRepository.AddAsync(new Container
            {
                ContainerId = container.ContainerId,
                CreatedAt = DateTime.UtcNow,
                Parcels = new List<Parcel>()
            }, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // check if container is already processed
        var existingResults 
            = await processingResultRepository.GetAllAsync(r => r.ContainerId == existingContainer.Id,
                [],
                cancellationToken);
        if (existingResults.Any())
        {
            throw new InvalidOperationException($"Container with id {container.ContainerId} has already been processed");
        }

        return existingContainer;
    }
    
    private async Task<ParcelProcessingResult> CreateParcelAndProcessingResultAsync(
        Parcel parcel,
        int containerId,
        string assignedDepartment,
        bool requiresInsuranceApproval,
        List<string> processingNotes,
        CancellationToken cancellationToken)
    {
       
        var parcelEntity = await parcelRepository.AddAsync(new Parcel
        {
            Recipient = parcel.Recipient,
            Weight = parcel.Weight,
            Value = parcel.Value,
            ContainerId = containerId,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        // Determine status based on insurance approval requirement
        var status = requiresInsuranceApproval ? "PendingForApproval" : "Assigned";
        
        var processingResult = await processingResultRepository.AddAsync(new ParcelProcessingResult
        {
            ParcelId = parcelEntity.Id,
            ContainerId = containerId,
            AssignedDepartment = assignedDepartment,
            RequiresInsuranceApproval = requiresInsuranceApproval,
            ProcessingNotes = string.Join("; ", processingNotes),
            Status = status,
            CreatedAt = DateTime.UtcNow,
            ProcessedAt = DateTime.UtcNow
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return processingResult;
    }

    private static string DetermineDepartment(decimal weight, ICollection<Department> departments)
    {
        var activeDepartments = departments.Where(d => d.IsActive).OrderBy(d => d.MinWeight).ToList();
        
        foreach (var department in activeDepartments.Where(department => weight <= department.MaxWeight))
        {
            return department.Name;
        }
        
        // If no department found, return the last one (highest weight range)
        return activeDepartments.LastOrDefault()?.Name ?? "Unknown";
    }
}