using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace UniversitiesManagement.Common.Text;

/// <summary>
/// Utilidades de texto compartidas por todas las capas. No contiene reglas del caso:
/// solo transforma cadenas (quitar tildes, recortar, convertir a CONSTANTE_EN_MAYUSCULAS).
/// </summary>
public static partial class TextNormalizer
{
    /// <summary>Quita tildes y diacríticos: "Pública" → "Publica".</summary>
    public static string RemoveDiacritics(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Convierte un texto libre en una constante: " examen de admisión " → "EXAMEN_DE_ADMISION".</summary>
    public static string ToConstantCase(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }
        var withoutAccents = RemoveDiacritics(value.Trim()).ToUpperInvariant();
        var underscored = NonAlphanumeric().Replace(withoutAccents, "_");
        return underscored.Trim('_');
    }

    /// <summary>Recorta espacios y colapsa los espacios internos repetidos.</summary>
    public static string CollapseSpaces(string value) => MultipleSpaces().Replace(value.Trim(), " ");

    [GeneratedRegex("[^A-Z0-9]+")]
    private static partial Regex NonAlphanumeric();

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex MultipleSpaces();
}
