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
/// CRUD de usuarios. Permisos: listar → ADMIN/REVIEWER; crear y eliminar → ADMIN; consultar y
/// editar → ADMIN, o el propio usuario sobre su cuenta.
/// </summary>
[ApiController]
[Route("api/v1/users")]
[Authorize]
[Produces("application/json")]
[Tags("2. Usuarios")]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiErrorResponse>(StatusCodes.Status403Forbidden)]
public sealed class UsersController(
    ICreateUserUseCase createUser,
    IGetUserByIdUseCase getUser,
    IListUsersUseCase listUsers,
    IUpdateUserUseCase updateUser,
    IDeleteUserUseCase deleteUser) : ControllerBase
{
    /// <summary>Lista todos los usuarios (ADMIN, REVIEWER).</summary>
    [HttpGet]
    [Authorize(Policy = AuthPolicies.AdminOrReviewer)]
    [ProducesResponseType<IReadOnlyList<UserRestResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserRestResponse>>> List(CancellationToken cancellationToken)
    {
        var users = await listUsers.ExecuteAsync(new ListUsersQuery(), User.ToActor(), cancellationToken);
        return Ok(users.Select(UserRestMapper.ToRest).ToList());
    }

    /// <summary>Consulta un usuario por id (ADMIN, REVIEWER o el mismo usuario).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<UserRestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserRestResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await getUser.ExecuteAsync(new GetUserByIdQuery(id), User.ToActor(), cancellationToken);
        return Ok(UserRestMapper.ToRest(user));
    }

    /// <summary>Crea un usuario con el rol indicado (solo ADMIN).</summary>
    [HttpPost]
    [Authorize(Roles = AuthPolicies.Admin)]
    [ProducesResponseType<UserRestResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserRestResponse>> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await createUser.ExecuteAsync(UserRestMapper.ToCommand(request), User.ToActor(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, UserRestMapper.ToRest(user));
    }

    /// <summary>Actualiza un usuario (ADMIN, o el propio usuario sin cambiar rol ni estado).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<UserRestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserRestResponse>> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await updateUser.ExecuteAsync(UserRestMapper.ToCommand(id, request), User.ToActor(), cancellationToken);
        return Ok(UserRestMapper.ToRest(user));
    }

    /// <summary>Elimina un usuario (solo ADMIN, y no su propia cuenta).</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AuthPolicies.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await deleteUser.ExecuteAsync(new DeleteUserCommand(id), User.ToActor(), cancellationToken);
        return NoContent();
    }
}
