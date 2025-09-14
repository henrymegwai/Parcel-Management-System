using System.Globalization;
using System.Xml.Linq;
using Parca.Domain.Entities;

namespace Parca.Infrastructure.Services;

public interface IXmlParserService
{
    Task<Container> ParseContainerXmlAsync(string xmlContent);
    Task<Container> ParseContainerFromFileAsync(string filePath);
}


public class XmlParserService : IXmlParserService
{
    public Task<Container> ParseContainerXmlAsync(string xmlContent)
    {
        var doc = XDocument.Parse(xmlContent);
        var containerElement = doc.Root;

        if (containerElement == null)
            throw new ArgumentException("Invalid XML content: missing root element");

        var container = new Container
        {
            ContainerId = containerElement.Element("Id")?.Value ?? string.Empty,
            ShippingDate = DateTime.Parse(containerElement.Element("ShippingDate")?.Value ?? 
                                          DateTime.Now.ToString(CultureInfo.InvariantCulture))
        };

        var parcelsElement = containerElement.Element("parcels");
        if (parcelsElement != null)
        {
            container.Parcels = parcelsElement.Elements("Parcel")
                .Select(ParseParcel)
                .ToList();
        }

        return Task.FromResult(container);
    }

    public async Task<Container> ParseContainerFromFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"XML file not found: {filePath}");

        var xmlContent = await File.ReadAllTextAsync(filePath);
        return await ParseContainerXmlAsync(xmlContent);
    }

    private static Parcel ParseParcel(XElement parcelElement)
    {
        try
        {
            var recipientElement = parcelElement.Element("Receipient");
            var recipient = new Recipient();

            if (recipientElement != null)
            {
                recipient.Name = recipientElement.Element("Name")?.Value ?? string.Empty;

                var addressElement = recipientElement.Element("Address");
                if (addressElement != null)
                {
                    var address = new Address
                    {
                        Street = addressElement.Element("Street")?.Value ?? string.Empty,
                        HouseNumber = addressElement.Element("HouseNumber")?.Value ?? string.Empty,
                        PostalCode = addressElement.Element("PostalCode")?.Value ?? string.Empty,
                        City = addressElement.Element("City")?.Value ?? string.Empty
                    };
                    
                    // Set up the relationship without circular dependency
                    recipient.Address = address;
                    address.Recipient = recipient;
                }
            }

            return new Parcel
            {
                Recipient = recipient,
                Weight = decimal.Parse(parcelElement.Element("Weight")?.Value ?? "0"),
                Value = decimal.Parse(parcelElement.Element("Value")?.Value ?? "0")
            };
        }
        catch (Exception ex)
        {
            throw new FormatException("Error parsing parcel XML element", ex);
        }
    }
}