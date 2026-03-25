using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using DioLabBoletos.Models;
using DioLabBoletos.Services;

namespace DioLabBoletos;

public class GerarCodigoBarras
{
    private readonly ILogger _logger;

    public GerarCodigoBarras(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<GerarCodigoBarras>();
    }

    [Function("barcode-generate")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        _logger.LogInformation("Recebida requisição para geração de código de barras.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var barcodeRequest = JsonSerializer.Deserialize<BarcodeRequest>(
            requestBody,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (barcodeRequest is null || barcodeRequest.Valor <= 0)
        {
            var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
            await badRequest.WriteAsJsonAsync(new { Mensagem = "Os campos 'dataVencimento' e 'valor' são obrigatórios." });
            return badRequest;
        }

        var codigoBarras = BarcodeService.GerarCodigo(barcodeRequest.DataVencimento, barcodeRequest.Valor);
        var imagemBase64 = BarcodeService.GerarImagemBase64(codigoBarras);

        _logger.LogInformation("Código de barras gerado: {CodigoBarras}", codigoBarras);

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new BarcodeResponse
        {
            Barcode = codigoBarras,
            ImagemBase64 = imagemBase64
        });

        return response;
    }
}
