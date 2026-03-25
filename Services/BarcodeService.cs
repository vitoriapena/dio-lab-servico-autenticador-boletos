using System;
using System.IO;
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;

namespace DioLabBoletos.Services;

public static class BarcodeService
{
    /// <summary>
    /// Gera um código de barras numérico de 47 dígitos no padrão bancário brasileiro simulado.
    /// O código começa com '3419' para ser reconhecido como válido pela regra de negócio do laboratório.
    /// </summary>
    public static string GerarCodigo(string dataVencimento, decimal valor)
    {
        // Prefixo padrão para passar na regra de validação do laboratório
        const string prefixo = "3419";

        // Bloco de vencimento: data no formato yyyyMMdd truncado para 8 dígitos
        var dataFormatada = dataVencimento.Replace("-", "").PadRight(8, '0')[..8];

        // Bloco de valor: valor em centavos com zero-padding
        var valorCentavos = ((long)(valor * 100)).ToString().PadLeft(10, '0');

        // Campo livre com dígitos aleatórios para completar até 47 dígitos totais
        var campoLivre = new Random().Next(100000, 999999).ToString();

        var codigo = $"{prefixo}{dataFormatada}{valorCentavos}{campoLivre}";

        // Garante exatamente 47 dígitos
        return codigo.Length > 47 ? codigo[..47] : codigo.PadRight(47, '0');
    }

    /// <summary>
    /// Gera a imagem do código de barras (Code128) em formato PNG codificado em Base64.
    /// </summary>
    public static string GerarImagemBase64(string codigoBarras)
    {
        var writer = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = 600,
                Height = 150,
                Margin = 10,
                PureBarcode = false
            },
            Renderer = new SKBitmapRenderer()
        };

        using var bitmap = writer.Write(codigoBarras);
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = new MemoryStream();
        data.SaveTo(stream);

        return Convert.ToBase64String(stream.ToArray());
    }
}
