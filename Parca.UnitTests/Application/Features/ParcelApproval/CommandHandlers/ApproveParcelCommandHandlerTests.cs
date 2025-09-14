using FluentAssertions;
using FluentResults;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Dtos;
using Parca.Application.Features.ParcelApproval.CommandHandlers;
using Parca.Application.Features.ParcelApproval.Commands;
using Parca.Application.Models;
using Parca.Domain.Entities;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using Xunit;

namespace Parca.UnitTests.Application.Features.ParcelApproval.CommandHandlers;

public class ApproveParcelCommandHandlerTests
{
    private readonly IRepository<ParcelProcessingResult> _processingResultRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ApproveParcelCommandHandler> _logger;
    private readonly ApproveParcelCommandHandler _sut;

    public ApproveParcelCommandHandlerTests()
    {
        _processingResultRepository = Substitute.For<IRepository<ParcelProcessingResult>>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _logger = Substitute.For<ILogger<ApproveParcelCommandHandler>>();
        _sut = new ApproveParcelCommandHandler(_processingResultRepository, _unitOfWork, _logger);
    }

    [Fact]
    public async Task Handle_WithValidApprovalRequest_ShouldApproveParcelSuccessfully()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 1,
            IsApproved = true,
            ApprovalNotes = "Approved for processing"
        };

        var command = new ApproveParcelCommand(request);

        var processingResult = new ParcelProcessingResult
        {
            Id = 1,
            ParcelId = 1,
            Status = "PendingForApproval",
            AssignedDepartment = "Heavy",
            ProcessingNotes = "High-value parcel requires approval",
            Parcel = new Parcel
            {
                Id = 1,
                Weight = 15.0m,
                Value = 1500m,
                Recipient = new Recipient { Name = "John Doe" }
            }
        };

        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.Message.Should().Be("Parcel successfully approved");

        processingResult.Status.Should().Be("Approved");
        processingResult.ApprovedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        processingResult.ApprovalNotes.Should().Be("Approved for processing");

        await _processingResultRepository.Received(1).UpdateAsync(processingResult);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithValidRejectionRequest_ShouldRejectParcelSuccessfully()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 1,
            IsApproved = false,
            ApprovalNotes = "Rejected due to insufficient documentation"
        };

        var command = new ApproveParcelCommand(request);

        var processingResult = new ParcelProcessingResult
        {
            Id = 1,
            ParcelId = 1,
            Status = "PendingForApproval",
            AssignedDepartment = "Heavy",
            ProcessingNotes = "High-value parcel requires approval",
            Parcel = new Parcel
            {
                Id = 1,
                Weight = 15.0m,
                Value = 1500m,
                Recipient = new Recipient { Name = "John Doe" }
            }
        };

        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.Message.Should().Be("Parcel successfully rejected");

        processingResult.Status.Should().Be("Rejected");
        processingResult.ApprovedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        processingResult.ApprovalNotes.Should().Be("Rejected due to insufficient documentation");

        await _processingResultRepository.Received(1).UpdateAsync(processingResult);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentParcel_ShouldReturnFailedResponse()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 999,
            IsApproved = true,
            ApprovalNotes = "Approved for processing"
        };

        var command = new ApproveParcelCommand(request);

        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns((ParcelProcessingResult?)null);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeFalse();
        result.Message.Should().Be("Parcel not found or not pending approval");

        await _processingResultRepository.DidNotReceive().UpdateAsync(Arg.Any<ParcelProcessingResult>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithParcelNotPendingApproval_ShouldReturnFailedResponse()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 1,
            IsApproved = true,
            ApprovalNotes = "Approved for processing"
        };

        var command = new ApproveParcelCommand(request);

        // The parcel exists but is not in "PendingForApproval" status, so the query should return null
        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns((ParcelProcessingResult?)null);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeFalse();
        result.Message.Should().Be("Parcel not found or not pending approval");

        await _processingResultRepository.DidNotReceive().UpdateAsync(Arg.Any<ParcelProcessingResult>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldReturnFailedResponse()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 1,
            IsApproved = true,
            ApprovalNotes = "Approved for processing"
        };

        var command = new ApproveParcelCommand(request);

        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeFalse();
        result.Message.Should().Be("Failed to process approval");
        result.Error.Should().NotBeNull();

        await _processingResultRepository.DidNotReceive().UpdateAsync(Arg.Any<ParcelProcessingResult>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithUnitOfWorkException_ShouldReturnFailedResponse()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 1,
            IsApproved = true,
            ApprovalNotes = "Approved for processing"
        };

        var command = new ApproveParcelCommand(request);

        var processingResult = new ParcelProcessingResult
        {
            Id = 1,
            ParcelId = 1,
            Status = "PendingForApproval",
            AssignedDepartment = "Heavy",
            ProcessingNotes = "High-value parcel requires approval",
            Parcel = new Parcel
            {
                Id = 1,
                Weight = 15.0m,
                Value = 1500m,
                Recipient = new Recipient { Name = "John Doe" }
            }
        };

        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(processingResult);

        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Save failed"));

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeFalse();
        result.Message.Should().Be("Failed to process approval");
        result.Error.Should().NotBeNull();

        await _processingResultRepository.Received(1).UpdateAsync(processingResult);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNullApprovalNotes_ShouldHandleGracefully()
    {
        // Arrange
        var request = new ApproveParcelRequest
        {
            ParcelProcessingResultId = 1,
            IsApproved = true,
            ApprovalNotes = null
        };

        var command = new ApproveParcelCommand(request);

        var processingResult = new ParcelProcessingResult
        {
            Id = 1,
            ParcelId = 1,
            Status = "PendingForApproval",
            AssignedDepartment = "Heavy",
            ProcessingNotes = "High-value parcel requires approval",
            Parcel = new Parcel
            {
                Id = 1,
                Weight = 15.0m,
                Value = 1500m,
                Recipient = new Recipient { Name = "John Doe" }
            }
        };

        _processingResultRepository.GetAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().BeTrue();
        result.Message.Should().Be("Parcel successfully approved");

        processingResult.Status.Should().Be("Approved");
        processingResult.ApprovedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        processingResult.ApprovalNotes.Should().BeNull();

        await _processingResultRepository.Received(1).UpdateAsync(processingResult);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
