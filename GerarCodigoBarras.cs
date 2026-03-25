using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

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
        [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
    {
        _logger.LogInformation("Gerando um novo código de barras fictício.");

        // Simulando a geração de um código de barras (iniciando com 341 para passar na nossa regra de validação)
        var random = new Random();
        var prefixo = "3419"; 
        var restante = string.Empty;
        
        for (int i = 0; i < 43; i++)
        {
            restante += random.Next(0, 10).ToString();
        }

        var codigoBarras = prefixo + restante;

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new 
        { 
            CodigoBarras = codigoBarras,
            Mensagem = "Código de barras gerado com sucesso."
        });

        return response;
    }
}
