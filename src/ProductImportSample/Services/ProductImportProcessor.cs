using System.IO.Compression;
using System.Xml.Serialization;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using ProductImportSample.Models;

namespace ProductImportSample.Services;

public class ProductImportProcessor : IProductImportProcessor
{
    private readonly ILogger<ProductImportProcessor> _logger;
    private readonly CosmosClient _cosmosClient;

    public ProductImportProcessor(
        ILogger<ProductImportProcessor> logger,
        CosmosClient cosmosClient)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
    }

    public async Task<ImportSummary> ProcessImport(
        Stream fileStream,
        string fileName,
        string opco)
    {
        var products = ReadProductsFromZip(fileStream);

        if (products.Count == 0)
            throw new InvalidOperationException("No products found");

        var container = await CreateProductsContainer(opco);

        await SaveProducts(container, products);

        return new ImportSummary
        {
            ImportedItems = products.Count
        };
    }

    private List<Product> ReadProductsFromZip(Stream fileStream)
    {
        using var zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Read);

        var xmlFile = zipArchive.Entries.FirstOrDefault();

        if (xmlFile == null)
            return new List<Product>();

        using var xmlStream = xmlFile.Open();

        var serializer = new XmlSerializer(typeof(ProductFile));

        var productFile =
            (ProductFile?)serializer.Deserialize(xmlStream);

        return productFile?.Products ?? new List<Product>();
    }

    private async Task<Container> CreateProductsContainer(string opco)
    {
        var database = _cosmosClient.GetDatabase("ProductsDb");

        var containerName =
            $"products_{opco}_{DateTime.UtcNow:yyyyMMddHHmmss}";

        var response =
            await database.CreateContainerIfNotExistsAsync(
                containerName,
                "/productNumber");

        return response.Container;
    }

    private async Task SaveProducts(
        Container container,
        IEnumerable<Product> products)
    {
        foreach (var product in products)
        {
            await container.UpsertItemAsync(
                product,
                new PartitionKey(product.ProductNumber));
        }
    }
}