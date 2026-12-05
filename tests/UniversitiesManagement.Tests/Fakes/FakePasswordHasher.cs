using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;

namespace UniversitiesManagement.Tests.Fakes;

/// <summary>Hash trivial y rápido para pruebas unitarias (el adaptador BCrypt se prueba aparte).</summary>
public sealed class FakePasswordHasher : IPasswordHasherPort
{
    public PasswordHash Hash(PlainPassword password) => new("hashed:" + password.Value);
    public bool Verify(string plainPassword, PasswordHash hash) => hash.Value == "hashed:" + plainPassword;
}
