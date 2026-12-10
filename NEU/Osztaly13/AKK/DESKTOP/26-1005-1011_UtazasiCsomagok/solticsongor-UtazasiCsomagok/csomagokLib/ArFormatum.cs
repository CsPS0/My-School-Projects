using System.Globalization;

namespace csomagokLib;

internal static class ArFormatum
{
    private static readonly NumberFormatInfo Szamformatum = new() { NumberGroupSeparator = " " };

    // 12000 -> "12 000 Ft"
    public static string Formaz(int ar) => $"{ar.ToString("#,0", Szamformatum)} Ft";
}
