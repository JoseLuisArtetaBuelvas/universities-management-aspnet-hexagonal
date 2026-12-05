using UniversitiesManagement.Domain.Constants;
using UniversitiesManagement.Domain.Exceptions;

namespace UniversitiesManagement.Domain.ValueObjects;

/// <summary>
/// Contraseña en texto plano recién recibida: entre 8 y 72 caracteres, con al menos una letra y
/// un número. Nunca se guarda: se convierte en <see cref="PasswordHash"/> con el puerto de hash.
/// </summary>
public sealed record PlainPassword
{
    public string Value { get; }

    public PlainPassword(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw InvalidValueException.Required("clave");
        }
        if (value.Length < UserConstants.PasswordMinLength)
        {
            throw InvalidValueException.TooShort("clave", UserConstants.PasswordMinLength);
        }
        if (value.Length > UserConstants.PasswordMaxLength)
        {
            throw InvalidValueException.TooLong("clave", UserConstants.PasswordMaxLength);
        }
        if (!value.Any(char.IsLetter) || !value.Any(char.IsDigit))
        {
            throw InvalidValueException.BadFormat("clave", "al menos una letra y un número");
        }
        Value = value;
    }

    /// <summary>Evita que la clave aparezca en logs o en depuración.</summary>
    public override string ToString() => "********";
}
