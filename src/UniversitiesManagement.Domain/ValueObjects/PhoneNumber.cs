using System.Text.RegularExpressions;
using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Teléfono colombiano de 10 dígitos. Se aceptan espacios y guiones al escribirlo.</summary>
public sealed partial record PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw InvalidValueException.Required("telefono");
        }
        var digits = Separators().Replace(value, string.Empty);
        if (!TenDigits().IsMatch(digits))
        {
            throw InvalidValueException.BadFormat("telefono", $"{UniversityConstants.PhoneLength} dígitos numéricos");
        }
        Value = digits;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"[\s\-()]")]
    private static partial Regex Separators();

    [GeneratedRegex(@"^\d{10}$")]
    private static partial Regex TenDigits();
}
