using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Security;

namespace UniversitiesManagement.Tests.Application;

public class BCryptPasswordHasherAdapterTests
{
    [Fact]
    public void Hash_no_contiene_la_clave_y_se_verifica()
    {
        var hasher = new BCryptPasswordHasherAdapter();
        var hash = hasher.Hash(new PlainPassword("Clave1234"));

        Assert.StartsWith("$2", hash.Value);
        Assert.DoesNotContain("Clave1234", hash.Value);
        Assert.True(hasher.Verify("Clave1234", hash));
        Assert.False(hasher.Verify("Clave12345", hash));
        Assert.False(hasher.Verify("Clave1234", new PasswordHash("no-es-un-hash")));
    }
}
