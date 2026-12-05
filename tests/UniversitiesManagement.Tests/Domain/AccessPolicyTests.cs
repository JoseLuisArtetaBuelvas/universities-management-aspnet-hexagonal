using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Policies;
using UniversitiesManagement.Tests.Fakes;

namespace UniversitiesManagement.Tests.Domain;

public class AccessPolicyTests
{
    [Fact]
    public void Solo_admin_gestiona_universidades()
    {
        AccessPolicy.EnsureCanManageUniversities(TestData.Admin);
        Assert.Throws<ForbiddenOperationException>(() => AccessPolicy.EnsureCanManageUniversities(TestData.Reviewer));
        Assert.Throws<ForbiddenOperationException>(() => AccessPolicy.EnsureCanManageUniversities(TestData.Member));
    }

    [Fact]
    public void Member_solo_consulta_y_edita_su_cuenta()
    {
        AccessPolicy.EnsureCanReadUser(TestData.Member, TestData.Member.UserId);
        AccessPolicy.EnsureCanUpdateUser(TestData.Member, TestData.Member.UserId);
        Assert.Throws<ForbiddenOperationException>(() => AccessPolicy.EnsureCanReadUser(TestData.Member, Guid.NewGuid()));
        Assert.Throws<ForbiddenOperationException>(() => AccessPolicy.EnsureCanUpdateUser(TestData.Member, Guid.NewGuid()));
    }

    [Fact]
    public void Admin_no_puede_eliminarse_ni_cambiar_su_rol()
    {
        AccessPolicy.EnsureCanDeleteUser(TestData.Admin, Guid.NewGuid());
        Assert.Throws<ForbiddenOperationException>(() => AccessPolicy.EnsureCanDeleteUser(TestData.Admin, TestData.Admin.UserId));
        Assert.Throws<ForbiddenOperationException>(() => AccessPolicy.EnsureCanChangeRoleOrStatus(TestData.Admin, TestData.Admin.UserId));
    }
}
