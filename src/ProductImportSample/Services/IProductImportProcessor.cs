using ProductImportSample.Models;

namespace ProductImportSample.Services;

public interface IProductImportProcessor
{
    Task<ImportSummary> ProcessImport(
        Stream fileStream,
        string fileName,
        string opco);
}