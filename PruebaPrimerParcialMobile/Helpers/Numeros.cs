using System.Globalization;

namespace PruebaPrimerParcialMobile.Helpers;

public static class Numeros
{
    public static bool TryParseDecimal(string? texto, out decimal valor) =>
        decimal.TryParse((texto ?? string.Empty).Trim().Replace(',', '.'),
            NumberStyles.Number, CultureInfo.InvariantCulture, out valor);

    public static string ATexto(decimal valor) => valor.ToString("0.##", CultureInfo.InvariantCulture);
}
