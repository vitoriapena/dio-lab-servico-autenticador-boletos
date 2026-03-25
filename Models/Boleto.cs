using System;

namespace DioLabBoletos.Models;

public class Boleto
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string CodigoBarras { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Pagador { get; set; } = string.Empty;
    public bool Valido { get; set; } = false;
    public string DataVencimento { get; set; } = string.Empty;
}
