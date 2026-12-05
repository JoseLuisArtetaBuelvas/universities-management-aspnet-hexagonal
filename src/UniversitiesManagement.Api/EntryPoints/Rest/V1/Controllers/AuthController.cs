using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversitiesManagement.Api.EntryPoints.Rest.Errors;
using UniversitiesManagement.Api.EntryPoints.Rest.Security;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Request;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Dtos.Response;
using UniversitiesManagement.Api.EntryPoints.Rest.V1.Mappers;
using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Ports.In;

namespace UniversitiesManagement.Api.EntryPoints.Rest.V1.Controllers;

/// <summary>Inicio de sesión, registro público y datos del usuario autenticado.</summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
[Tags("1. Autenticación")]
public sealed class AuthController(
    ILoginUseCase login, IRegisterUserUseCase register, IGetUserByIdUseCase getUser) : ControllerBase
{
    /// <summary>Inicia sesión y devuelve un JWT.</summary>
    /// <remarks>Copia el <c>accessToken</c> y úsalo en el botón <b>Authorize</b> o en el header <c>Authorization: Bearer &lt;token&gt;</c>.</remarks>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginRestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginRestResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await login.ExecuteAsync(UserRestMapper.ToCommand(request), cancellationToken);
        return Ok(UserRestMapper.ToRest(result));
    }

    /// <summary>Registro público. Crea una cuenta con rol MEMBER.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType<UserRestResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserRestResponse>> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var user = await register.ExecuteAsync(UserRestMapper.ToCommand(request), cancellationToken);
        return Created($"/api/v1/users/{user.Id}", UserRestMapper.ToRest(user));
    }

    /// <summary>Devuelve el usuario dueño del token.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<UserRestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiErrorResponse>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserRestResponse>> Me(CancellationToken cancellationToken)
    {
        var actor = User.ToActor();
        var user = await getUser.ExecuteAsync(new GetUserByIdQuery(actor.UserId), actor, cancellationToken);
        return Ok(UserRestMapper.ToRest(user));
    }
}
