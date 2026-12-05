using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitiesManagement.Api.EntryPoints.Rest.Errors;
using UniversitiesManagement.Api.EntryPoints.Rest.Security;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Response;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Mappers;
using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Ports.In;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Controllers;

/// <summary>
/// CRUD de universidades (Ejercicio 2). Consultar: cualquier usuario autenticado.
/// Crear, modificar y eliminar: solo ADMIN.
/// </summary>
[ApiController]
[Route("api/v1/universities")]
[Authorize]
[Produces("application/json")]
[Tags("3. Universidades")]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
public sealed class UniversitiesController(
    ICreateUniversityUseCase createUniversity,
    IGetUniversityByIdUseCase getUniversity,
    IListUniversitiesUseCase listUniversities,
    IUpdateUniversityUseCase updateUniversity,
    IDeleteUniversityUseCase deleteUniversity) : ControllerBase
{
    /// <summary>Lista universidades, con filtros opcionales por ciudad y categoría.</summary>
    /// <param name="ciudad">Ciudad exacta, sin distinguir mayúsculas. Ej.: Cartagena.</param>
    /// <param name="categoria">PUBLICA o PRIVADA.</param>
    /// <param name="cancellationToken">Cancelación de la petición.</param>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UniversityRestResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<UniversityRestResponse>>> List(
        [FromQuery] string? ciudad, [FromQuery] string? categoria, CancellationToken cancellationToken)
    {
        var universities = await listUniversities.ExecuteAsync(
            new ListUniversitiesQuery(ciudad, categoria), User.ToActor(), cancellationToken);
        return Ok(universities.Select(UniversityRestMapper.ToRest).ToList());
    }

    /// <summary>Consulta una universidad por id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<UniversityRestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UniversityRestResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var university = await getUniversity.ExecuteAsync(new GetUniversityByIdQuery(id), User.ToActor(), cancellationToken);
        return Ok(UniversityRestMapper.ToRest(university));
    }

    /// <summary>Registra una universidad (solo ADMIN). El nombre debe ser único.</summary>
    [HttpPost]
    [Authorize(Roles = AuthPolicies.Admin)]
    [ProducesResponseType<UniversityRestResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UniversityRestResponse>> Create([FromBody] UniversityRequest request, CancellationToken cancellationToken)
    {
        var university = await createUniversity.ExecuteAsync(
            UniversityRestMapper.ToCreateCommand(request), User.ToActor(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = university.Id }, UniversityRestMapper.ToRest(university));
    }

    /// <summary>Reemplaza los datos de una universidad (solo ADMIN).</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = AuthPolicies.Admin)]
    [ProducesResponseType<UniversityRestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UniversityRestResponse>> Update(Guid id, [FromBody] UniversityRequest request, CancellationToken cancellationToken)
    {
        var university = await updateUniversity.ExecuteAsync(
            UniversityRestMapper.ToUpdateCommand(id, request), User.ToActor(), cancellationToken);
        return Ok(UniversityRestMapper.ToRest(university));
    }

    /// <summary>Elimina una universidad (solo ADMIN).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AuthPolicies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await deleteUniversity.ExecuteAsync(new DeleteUniversityCommand(id), User.ToActor(), cancellationToken);
        return NoContent();
    }
}
