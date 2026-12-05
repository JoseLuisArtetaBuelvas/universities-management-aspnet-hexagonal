namespace UniversitiesManagement.Domain.Exceptions;

/// <summary>Un dato no cumple una regla del caso (longitud, formato, rango, valor permitido).</summary>
public sealed class InvalidValueException(string field, string message)
    : DomainException("INVALID_VALUE", message)
{
    public string Field { get; } = field;

    public static InvalidValueException Required(string field) =>
        new(field, $"El campo '{field}' es obligatorio.");

    public static InvalidValueException TooShort(string field, int min) =>
        new(field, $"El campo '{field}' debe tener al menos {min} caracteres.");

    public static InvalidValueException TooLong(string field, int max) =>
        new(field, $"El campo '{field}' no puede superar {max} caracteres.");

    public static InvalidValueException BadFormat(string field, string expected) =>
        new(field, $"El campo '{field}' no tiene un formato válido: {expected}.");

    public static InvalidValueException OutOfRange(string field, int min, int max) =>
        new(field, $"El campo '{field}' debe estar entre {min} y {max}.");

    public static InvalidValueException NotAllowed(string field, string? value, IEnumerable<string> allowed) =>
        new(field, $"El valor '{value}' no es válido para '{field}'. Valores permitidos: {string.Join(", ", allowed)}.");
}
