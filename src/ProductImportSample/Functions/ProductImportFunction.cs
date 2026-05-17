using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using ProductImportSample.Services;

namespace ProductImportSample.Functions;

public class ProductImportFunction
{
    private readonly ILogger<ProductImportFunction> _logger;
    private readonly IProductImportProcessor _productImportProcessor;

    public ProductImportFunction(
        ILogger<ProductImportFunction> logger,
        IProductImportProcessor productImportProcessor)
    {
        _logger = logger;
        _productImportProcessor = productImportProcessor;
    }

    [FunctionName("ImportProducts")]
    public async Task<IActionResult> ImportProducts(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "products/{opco}/import")]
        HttpRequest request,
        string opco)
    {
        try
        {
            _logger.LogInformation("Import request received");

            if (request == null)
                return new BadRequestObjectResult("Request is empty");

            if (string.IsNullOrWhiteSpace(opco))
                return new BadRequestObjectResult("Opco is required");

            if (!request.HasFormContentType)
                return new BadRequestObjectResult("Request must contain form-data");

            var uploadedFiles = request.Form?.Files;

            if (uploadedFiles == null || uploadedFiles.Count == 0)
                return new BadRequestObjectResult("No file uploaded");

            var uploadedFile = uploadedFiles.First();

            var extension = Path.GetExtension(uploadedFile.FileName);

            if (!extension.Equals(".zip", StringComparison.OrdinalIgnoreCase))
                return new BadRequestObjectResult("Only zip files are supported");

            opco = opco.Trim().ToLower();

            var importSummary = await _productImportProcessor.ProcessImport(
                uploadedFile.OpenReadStream(),
                uploadedFile.FileName,
                opco);

            return new OkObjectResult(importSummary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import failed");
            throw;
        }
    }
}