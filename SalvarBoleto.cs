using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using DioLabBoletos.Models;

namespace DioLabBoletos;

public class SalvarBoleto
{
    private readonly ILogger _logger;

    public SalvarBoleto(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<SalvarBoleto>();
    }

    [Function("SalvarBoleto")]
    [CosmosDBOutput(databaseName: "BoletoDB", containerName: "Boletos", Connection = "CosmosDBConnection")]
    public Boleto Run(
        [QueueTrigger("boletos-queue", Connection = "AzureWebJobsStorage")] Boleto boletoMsg)
    {
        _logger.LogInformation($"Processando fila. Salvando Boleto ID: {boletoMsg.Id}");

        // Validar na gravação para persistir estado
        boletoMsg.Valido = !string.IsNullOrEmpty(boletoMsg.CodigoBarras) && boletoMsg.CodigoBarras.StartsWith("341");
        
        return boletoMsg; // Retorna o objeto para ser gravado no Cosmos DB
    }
}
