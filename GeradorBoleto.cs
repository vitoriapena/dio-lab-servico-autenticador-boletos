using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using DioLabBoletos.Models;

namespace DioLabBoletos;

public class GeradorBoleto
{
    private readonly ILogger _logger;

    public GeradorBoleto(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<GeradorBoleto>();
    }

    [Function("GeradorBoleto")]
    public async Task<GeradorBoletoOutput> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        _logger.LogInformation("Recebida requisição para gerar boleto.");

        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var boleto = JsonSerializer.Deserialize<Boleto>(requestBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) 
            ?? new Boleto();

        // Se não foi enviado um código de barras na requisição, geramos um automaticamente
        if (string.IsNullOrEmpty(boleto.CodigoBarras))
        {
            var random = new Random();
            var prefixo = "3419"; 
            var restante = string.Empty;
            
            for (int i = 0; i < 43; i++)
            {
                restante += random.Next(0, 10).ToString();
            }
            
            boleto.CodigoBarras = prefixo + restante;
            _logger.LogInformation($"Código de barras gerado: {boleto.CodigoBarras}");
        }

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new { 
            Mensagem = "Boleto enviado para processamento", 
            Boleto = boleto 
        });

        return new GeradorBoletoOutput
        {
            Response = response,
            BoletoQueueMessage = boleto
        };
    }
}

public class GeradorBoletoOutput
{
    [QueueOutput("boletos-queue", Connection = "AzureWebJobsStorage")]
    public Boleto? BoletoQueueMessage { get; set; }

    public HttpResponseData? Response { get; set; }
}
