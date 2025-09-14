using FluentAssertions;
using Parca.Infrastructure.Services;
using Xunit;

namespace Parca.UnitTests.Infrastructure.Services;

public class XmlParserServiceTests
{
    private readonly XmlParserService _sut = new();

    [Fact]
    public async Task ParseContainerXmlAsync_WithValidXml_ShouldParseCorrectly()
    {
        // Arrange
        const string xmlContent = @"<?xml version=""1.0""?>
<Container xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
    <Parcel>
      <Receipient>
        <Name>John Doe</Name>
        <Address>
          <Street>Test Street</Street>
          <HouseNumber>123</HouseNumber>
          <PostalCode>1234AB</PostalCode>
          <City>Test City</City>
        </Address>
      </Receipient>
      <Weight>2.5</Weight>
      <Value>500</Value>
    </Parcel>
  </parcels>
</Container>";

        // Act
        var result = await _sut.ParseContainerXmlAsync(xmlContent);

        // Assert
        result.ContainerId.Should().Be("12345");
        result.ShippingDate.Should().Be(new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc));
        result.Parcels.Should().HaveCount(1);
        
        var parcel = result.Parcels.First();
        parcel.Recipient!.Name.Should().Be("John Doe");
        parcel.Recipient.Address!.Street.Should().Be("Test Street");
        parcel.Recipient.Address.HouseNumber.Should().Be("123");
        parcel.Recipient.Address.PostalCode.Should().Be("1234AB");
        parcel.Recipient.Address.City.Should().Be("Test City");
        parcel.Weight.Should().Be(2.5m);
        parcel.Value.Should().Be(500m);
    }

    [Fact]
    public async Task ParseContainerXmlAsync_WithInvalidXml_ShouldThrowXmlException()
    {
        // Arrange
        var invalidXml = "invalid xml content";

        // Act & Assert
        await Assert.ThrowsAsync<System.Xml.XmlException>(() => 
            _sut.ParseContainerXmlAsync(invalidXml));
    }

    [Fact]
    public async Task ParseContainerXmlAsync_WithEmptyParcels_ShouldReturnEmptyList()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
  </parcels>
</Container>";

        // Act
        var result = await _sut.ParseContainerXmlAsync(xmlContent);

        // Assert
        result.ShippingDate.Should().Be(new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc));
        result.Parcels.Should().BeEmpty();
    }

    [Fact]
    public async Task ParseContainerXmlAsync_WithMultipleParcels_ShouldParseAllParcels()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
    <Parcel>
      <Receipient>
        <Name>John Doe</Name>
        <Address>
          <Street>Test Street 1</Street>
          <HouseNumber>123</HouseNumber>
          <PostalCode>1234AB</PostalCode>
          <City>Test City 1</City>
        </Address>
      </Receipient>
      <Weight>2.5</Weight>
      <Value>500</Value>
    </Parcel>
    <Parcel>
      <Receipient>
        <Name>Jane Smith</Name>
        <Address>
          <Street>Test Street 2</Street>
          <HouseNumber>456</HouseNumber>
          <PostalCode>5678CD</PostalCode>
          <City>Test City 2</City>
        </Address>
      </Receipient>
      <Weight>5.0</Weight>
      <Value>1000</Value>
    </Parcel>
  </parcels>
</Container>";

        // Act
        var result = await _sut.ParseContainerXmlAsync(xmlContent);

        // Assert
        result.Parcels.Should().HaveCount(2);
        
        var parcels = result.Parcels.ToList();
        parcels[0].Recipient!.Name.Should().Be("John Doe");
        parcels[0].Weight.Should().Be(2.5m);
        parcels[0].Value.Should().Be(500m);
        
        parcels[1].Recipient!.Name.Should().Be("Jane Smith");
        parcels[1].Weight.Should().Be(5.0m);
        parcels[1].Value.Should().Be(1000m);
    }
}
