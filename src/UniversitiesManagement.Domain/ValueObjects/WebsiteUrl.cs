using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>Sitio web absoluto con esquema http o https y un dominio con punto.</summary>
public sealed record WebsiteUrl
{
    public string Value { get; }

    public WebsiteUrl(string? value)
    {
        var normalized = Guard.Text(value, "web", 10, UniversityConstants.WebsiteMaxLength);
        var valid = Uri.TryCreate(normalized, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && uri.Host.Contains('.');
        if (!valid)
        {
            throw InvalidValueException.BadFormat("web", "https://dominio.edu.co");
        }
        Value = normalized.TrimEnd('/');
    }

    public override string ToString() => Value;
}
