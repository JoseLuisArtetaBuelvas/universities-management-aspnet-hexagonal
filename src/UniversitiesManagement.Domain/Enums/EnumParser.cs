using UniversitiesManagement.Common.Text;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.Enums;

/// <summary>
/// Convierte texto libre en un valor de enum del dominio: acepta tildes, espacios y minúsculas
/// ("Pública", "examen de admisión") y rechaza cualquier valor fuera de la lista.
/// </summary>
public static class EnumParser
{
    private static readonly Dictionary<string, UniversityAccess> AccessAliases = new()
    {
        ["EXAMEN_DE_ADMISION"] = UniversityAccess.EXAMEN_ADMISION,
        ["SABER_11"] = UniversityAccess.ICFES,
        ["PRUEBAS_SABER_11"] = UniversityAccess.ICFES,
    };

    public static TEnum Parse<TEnum>(string? value, string field) where TEnum : struct, Enum
    {
        var normalized = TextNormalizer.ToConstantCase(value);
        if (normalized.Length == 0)
        {
            throw InvalidValueException.Required(field);
        }
        if (Enum.TryParse<TEnum>(normalized, ignoreCase: false, out var parsed) && Enum.IsDefined(parsed))
        {
            return parsed;
        }
        if (typeof(TEnum) == typeof(UniversityAccess) && AccessAliases.TryGetValue(normalized, out var alias))
        {
            return (TEnum)(object)alias;
        }
        throw InvalidValueException.NotAllowed(field, value, Enum.GetNames<TEnum>());
    }
}
