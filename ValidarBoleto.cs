using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using DioLabBoletos.Models;

namespace DioLabBoletos;

public class ValidarBoleto
{
    private readonly ILogger _logger;

    public ValidarBoleto(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<ValidarBoleto>();
    }

    [Function("ValidarBoleto")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        _logger.LogInformation("Validando código de barras do boleto.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var data = JsonSerializer.Deserialize<Boleto>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Regra simples para o laboratório
        var isValid = !string.IsNullOrEmpty(data?.CodigoBarras) && data.CodigoBarras.StartsWith("341"); 

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new { 
            CodigoBarras = data?.CodigoBarras, 
            Valido = isValid,
            Mensagem = isValid ? "Boleto validado com sucesso." : "Boleto inválido."
        });

        return response;
    }
}
