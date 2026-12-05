using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Services.Universities;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Tests.Fakes;

namespace UniversitiesManagement.Tests.Application;

public class UniversityServicesTests
{
    private readonly InMemoryUniversityRepository _repository = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Crear_guarda_la_universidad_con_su_creador()
    {
        var created = await new CreateUniversityService(_repository, _clock)
            .ExecuteAsync(new CreateUniversityCommand(TestData.University()), TestData.Admin);

        Assert.Equal("PUBLICA", created.Category);
        Assert.Equal("6056699800", created.Phone);
        Assert.Equal(TestData.Admin.UserId, created.CreatedBy);
        Assert.NotNull(await _repository.FindByIdAsync(created.Id));
    }

    [Fact]
    public async Task Crear_rechaza_nombre_repetido_sin_importar_mayusculas()
    {
        var service = new CreateUniversityService(_repository, _clock);
        await service.ExecuteAsync(new CreateUniversityCommand(TestData.University()), TestData.Admin);

        await Assert.ThrowsAsync<UniversityAlreadyExistsException>(() =>
            service.ExecuteAsync(new CreateUniversityCommand(TestData.University("UNIVERSIDAD DE CARTAGENA")), TestData.Admin));
    }

    [Fact]
    public async Task Crear_rechaza_carreras_sin_sedes()
    {
        var error = await Assert.ThrowsAsync<InvalidValueException>(() => new CreateUniversityService(_repository, _clock)
            .ExecuteAsync(new CreateUniversityCommand(TestData.University(careers: 10, campuses: 0)), TestData.Admin));
        Assert.Equal("numSedes", error.Field);
    }

    [Fact]
    public async Task Member_no_puede_crear()
    {
        await Assert.ThrowsAsync<ForbiddenOperationException>(() => new CreateUniversityService(_repository, _clock)
            .ExecuteAsync(new CreateUniversityCommand(TestData.University()), TestData.Member));
        Assert.Empty(await _repository.FindAllAsync(new()));
    }

    [Fact]
    public async Task Actualizar_permite_conservar_el_mismo_nombre_y_cambia_fecha()
    {
        var created = await new CreateUniversityService(_repository, _clock)
            .ExecuteAsync(new CreateUniversityCommand(TestData.University()), TestData.Admin);
        _clock.UtcNow = _clock.UtcNow.AddHours(1);

        var updated = await new UpdateUniversityService(_repository, _clock).ExecuteAsync(
            new UpdateUniversityCommand(created.Id, TestData.University(campuses: 5)), TestData.Admin);

        Assert.Equal(5, updated.CampusesCount);
        Assert.True(updated.UpdatedAt > updated.CreatedAt);
    }

    [Fact]
    public async Task Actualizar_rechaza_nombre_de_otra_universidad()
    {
        var create = new CreateUniversityService(_repository, _clock);
        await create.ExecuteAsync(new CreateUniversityCommand(TestData.University("Universidad A")), TestData.Admin);
        var second = await create.ExecuteAsync(new CreateUniversityCommand(TestData.University("Universidad B")), TestData.Admin);

        await Assert.ThrowsAsync<UniversityAlreadyExistsException>(() => new UpdateUniversityService(_repository, _clock)
            .ExecuteAsync(new UpdateUniversityCommand(second.Id, TestData.University("universidad a")), TestData.Admin));
    }

    [Fact]
    public async Task Consultar_o_eliminar_inexistente_lanza_no_encontrada()
    {
        var id = Guid.NewGuid();
        await Assert.ThrowsAsync<UniversityNotFoundException>(() =>
            new GetUniversityByIdService(_repository).ExecuteAsync(new GetUniversityByIdQuery(id), TestData.Member));
        await Assert.ThrowsAsync<UniversityNotFoundException>(() =>
            new DeleteUniversityService(_repository).ExecuteAsync(new DeleteUniversityCommand(id), TestData.Admin));
    }

    [Fact]
    public async Task Listar_filtra_por_ciudad_y_categoria()
    {
        var create = new CreateUniversityService(_repository, _clock);
        await create.ExecuteAsync(new CreateUniversityCommand(TestData.University("Universidad A")), TestData.Admin);
        await create.ExecuteAsync(new CreateUniversityCommand(TestData.University("Universidad B") with { City = "Cali", Category = "PRIVADA" }), TestData.Admin);
        var list = new ListUniversitiesService(_repository);

        Assert.Single(await list.ExecuteAsync(new ListUniversitiesQuery(City: "cali"), TestData.Member));
        Assert.Single(await list.ExecuteAsync(new ListUniversitiesQuery(Category: "pública"), TestData.Member));
        Assert.Equal(2, (await list.ExecuteAsync(new ListUniversitiesQuery(), TestData.Member)).Count);
    }
}
