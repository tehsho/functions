using System.Xml.Serialization;

namespace ProductImportSample.Models;

[XmlRoot("Products")]
public class ProductFile
{
    [XmlElement("Product")]
    public List<Product> Products { get; set; } = new();
}