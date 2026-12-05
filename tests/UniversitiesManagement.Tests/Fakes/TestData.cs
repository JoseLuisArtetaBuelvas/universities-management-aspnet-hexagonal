using UniversitiesManagement.Application.Dtos.Request;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;

namespace UniversitiesManagement.Tests.Fakes;

public static class TestData
{
    public static readonly Actor Admin = new(Guid.NewGuid(), UserRole.ADMIN);
    public static readonly Actor Reviewer = new(Guid.NewGuid(), UserRole.REVIEWER);
    public static readonly Actor Member = new(Guid.NewGuid(), UserRole.MEMBER);

    public static UniversityDataRequest University(string name = "Universidad de Cartagena", int careers = 40, int campuses = 4) => new(
        name, "Pública", "https://www.unicartagena.edu.co", "William Malkun", "rectoria@unicartagena.edu.co",
        "ICFES", "605 669 9800", "Cartagena", careers, campuses);
}
