namespace DioLabBoletos.Models;

public class BarcodeRequest
{
    public string DataVencimento { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}

public class BarcodeResponse
{
    public string Barcode { get; set; } = string.Empty;
    public string ImagemBase64 { get; set; } = string.Empty;
}
