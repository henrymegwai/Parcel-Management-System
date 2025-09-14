using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Parca.Api.Contracts;

public class ProcessContainerRequest
{
    /// <summary>
    /// The XML file containing container and parcel data
    /// </summary>
    [Required(ErrorMessage = "XML file is required")]
    public IFormFile XmlFile { get; set; } = null!;
    
    /// <summary>
    /// Optional processing rule name to use for parcel processing
    /// </summary>
    public int ProcessingRuleName { get; init; }
}
