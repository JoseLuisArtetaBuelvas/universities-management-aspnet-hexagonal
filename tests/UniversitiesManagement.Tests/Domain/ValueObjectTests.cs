using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Tests.Domain;

public class ValueObjectTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("UC")]
    public void UniversityName_rechaza_vacio_o_corto(string value)
    {
        var error = Assert.Throws<InvalidValueException>(() => new UniversityName(value));
        Assert.Equal("nombre", error.Field);
    }

    [Fact]
    public void UniversityName_colapsa_espacios() =>
        Assert.Equal("Universidad del Norte", new UniversityName("  Universidad   del Norte ").Value);

    [Theory]
    [InlineData("605 669 9800", "6056699800")]
    [InlineData("300-123-4567", "3001234567")]
    public void PhoneNumber_acepta_separadores(string value, string expected) =>
        Assert.Equal(expected, new PhoneNumber(value).Value);

    [Theory]
    [InlineData("12345")]
    [InlineData("60566998001")]
    [InlineData("60566A9800")]
    public void PhoneNumber_exige_10_digitos(string value) =>
        Assert.Throws<InvalidValueException>(() => new PhoneNumber(value));

    [Theory]
    [InlineData("www.udc.edu.co")]
    [InlineData("ftp://udc.edu.co")]
    [InlineData("https://localhost")]
    public void WebsiteUrl_exige_http_y_dominio(string value) =>
        Assert.Throws<InvalidValueException>(() => new WebsiteUrl(value));

    [Fact]
    public void EmailAddress_normaliza_a_minusculas() =>
        Assert.Equal("rectoria@udc.edu.co", new EmailAddress(" Rectoria@UDC.edu.co ").Value);

    [Theory]
    [InlineData("sin-arroba.com")]
    [InlineData("a@b")]
    public void EmailAddress_rechaza_formato_invalido(string value) =>
        Assert.Throws<InvalidValueException>(() => new EmailAddress(value));

    [Theory]
    [InlineData(-1)]
    [InlineData(1001)]
    public void CareersCount_fuera_de_rango(int value) =>
        Assert.Throws<InvalidValueException>(() => new CareersCount(value));

    [Theory]
    [InlineData("corta1")]
    [InlineData("solamenteletras")]
    [InlineData("1234567890")]
    public void PlainPassword_exige_8_caracteres_con_letra_y_numero(string value) =>
        Assert.Throws<InvalidValueException>(() => new PlainPassword(value));

    [Fact]
    public void PlainPassword_no_se_imprime() => Assert.Equal("********", new PlainPassword("Clave1234").ToString());

    [Theory]
    [InlineData("Pública", UniversityCategory.PUBLICA)]
    [InlineData("privada", UniversityCategory.PRIVADA)]
    public void EnumParser_acepta_tildes_y_minusculas(string value, UniversityCategory expected) =>
        Assert.Equal(expected, EnumParser.Parse<UniversityCategory>(value, "categoria"));

    [Theory]
    [InlineData("examen de admisión", UniversityAccess.EXAMEN_ADMISION)]
    [InlineData("Saber 11", UniversityAccess.ICFES)]
    public void EnumParser_acepta_alias_de_acceso(string value, UniversityAccess expected) =>
        Assert.Equal(expected, EnumParser.Parse<UniversityAccess>(value, "acceso"));

    [Fact]
    public void EnumParser_rechaza_valor_desconocido()
    {
        var error = Assert.Throws<InvalidValueException>(() => EnumParser.Parse<UniversityCategory>("mixta", "categoria"));
        Assert.Contains("PUBLICA", error.Message);
    }
}
