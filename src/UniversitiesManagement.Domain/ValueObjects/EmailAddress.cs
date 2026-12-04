using System.Text.RegularExpressions;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Correo electrónico en minúsculas con formato usuario@dominio.tld.</summary>
public sealed partial record EmailAddress
{
    public string Value { get; }

    public EmailAddress(string? value, string field = "email", int maxLength = 150)
    {
        var normalized = Guard.Text(value, field, 6, maxLength).ToLowerInvariant();
        if (!EmailPattern().IsMatch(normalized))
        {
            throw InvalidValueException.BadFormat(field, "usuario@dominio.com");
        }
        Value = normalized;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[a-z0-9._%+\-]+@[a-z0-9.\-]+\.[a-z]{2,}$")]
    private static partial Regex EmailPattern();
}
