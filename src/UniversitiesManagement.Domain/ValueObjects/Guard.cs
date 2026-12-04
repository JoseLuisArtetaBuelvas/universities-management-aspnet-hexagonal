using UniversitiesManagement.Common.Text;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Validaciones reutilizadas por los value objects. Lanzan <see cref="InvalidValueException"/>.</summary>
internal static class Guard
{
    public static string Text(string? value, string field, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw InvalidValueException.Required(field);
        }
        var normalized = TextNormalizer.CollapseSpaces(value);
        if (normalized.Length < min)
        {
            throw InvalidValueException.TooShort(field, min);
        }
        if (normalized.Length > max)
        {
            throw InvalidValueException.TooLong(field, max);
        }
        return normalized;
    }

    public static int Range(int value, string field, int min, int max)
    {
        if (value < min || value > max)
        {
            throw InvalidValueException.OutOfRange(field, min, max);
        }
        return value;
    }
}
