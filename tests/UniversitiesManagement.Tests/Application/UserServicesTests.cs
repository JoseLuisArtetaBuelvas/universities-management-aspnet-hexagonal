using UniversitiesManagement.Application.Dtos.Commands;
using UniversitiesManagement.Application.Dtos.Queries;
using UniversitiesManagement.Application.Dtos.Response;
using UniversitiesManagement.Application.Services.Auth;
using UniversitiesManagement.Application.Services.Users;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Exceptions;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Tests.Fakes;

namespace UniversitiesManagement.Tests.Application;

public class UserServicesTests
{
    private readonly InMemoryUserRepository _users = new();
    private readonly FakePasswordHasher _hasher = new();
    private readonly FakeClock _clock = new();

    private sealed class FakeTokens : ITokenGeneratorPort
    {
        public AccessToken Generate(User user) => new($"token-{user.Id}", DateTime.UtcNow.AddHours(1));
    }

    private Task<UserResponse> Register(string email = "ana@example.com", string password = "Clave1234") =>
        new RegisterUserService(_users, _hasher, _clock).ExecuteAsync(new RegisterUserCommand("Ana Ruiz", email, password));

    [Fact]
    public async Task Registro_crea_member_activo_y_guarda_hash()
    {
        var user = await Register();
        var stored = await _users.FindByIdAsync(user.Id);

        Assert.Equal("MEMBER", user.Role);
        Assert.Equal("ACTIVE", user.Status);
        Assert.NotEqual("Clave1234", stored!.Password.Value);
    }

    [Fact]
    public async Task Registro_rechaza_correo_repetido()
    {
        await Register();
        await Assert.ThrowsAsync<UserAlreadyExistsException>(() => Register("ANA@example.com"));
    }

    [Fact]
    public async Task Login_valido_devuelve_token_bearer()
    {
        await Register();
        var result = await new LoginService(_users, _hasher, new FakeTokens()).ExecuteAsync(new LoginCommand("ana@example.com", "Clave1234"));
        Assert.Equal("Bearer", result.TokenType);
        Assert.StartsWith("token-", result.AccessToken);
    }

    [Theory]
    [InlineData("ana@example.com", "OtraClave99")]
    [InlineData("nadie@example.com", "Clave1234")]
    [InlineData("", "")]
    public async Task Login_invalido_lanza_credenciales_invalidas(string email, string password)
    {
        await Register();
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            new LoginService(_users, _hasher, new FakeTokens()).ExecuteAsync(new LoginCommand(email, password)));
    }

    [Fact]
    public async Task Login_de_cuenta_bloqueada_falla()
    {
        var user = await Register();
        await new UpdateUserService(_users, _hasher, _clock).ExecuteAsync(
            new UpdateUserCommand(user.Id, "Ana Ruiz", "ana@example.com", null, null, "BLOCKED"), TestData.Admin);

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            new LoginService(_users, _hasher, new FakeTokens()).ExecuteAsync(new LoginCommand("ana@example.com", "Clave1234")));
    }

    [Fact]
    public async Task Member_edita_su_perfil_pero_no_su_rol()
    {
        var user = await Register();
        var self = new Actor(user.Id, UserRole.MEMBER);
        var update = new UpdateUserService(_users, _hasher, _clock);

        var renamed = await update.ExecuteAsync(new UpdateUserCommand(user.Id, "Ana María Ruiz", "ana@example.com", null, "MEMBER", null), self);
        Assert.Equal("Ana María Ruiz", renamed.Name);

        await Assert.ThrowsAsync<ForbiddenOperationException>(() =>
            update.ExecuteAsync(new UpdateUserCommand(user.Id, "Ana", "ana@example.com", null, "ADMIN", null), self));
        Assert.Equal(UserRole.MEMBER, (await _users.FindByIdAsync(user.Id))!.Role);
    }

    [Fact]
    public async Task Actualizar_clave_cambia_el_hash()
    {
        var user = await Register();
        await new UpdateUserService(_users, _hasher, _clock).ExecuteAsync(
            new UpdateUserCommand(user.Id, "Ana Ruiz", "ana@example.com", "NuevaClave1", null, null), new Actor(user.Id, UserRole.MEMBER));

        Assert.True(_hasher.Verify("NuevaClave1", (await _users.FindByIdAsync(user.Id))!.Password));
    }

    [Fact]
    public async Task Admin_crea_usuario_con_rol_y_reviewer_lista()
    {
        var created = await new CreateUserService(_users, _hasher, _clock).ExecuteAsync(
            new CreateUserCommand("Rita Gil", "rita@example.com", "Clave1234", "reviewer"), TestData.Admin);
        Assert.Equal("REVIEWER", created.Role);

        Assert.Single(await new ListUsersService(_users).ExecuteAsync(new ListUsersQuery(), TestData.Reviewer));
        await Assert.ThrowsAsync<ForbiddenOperationException>(() =>
            new ListUsersService(_users).ExecuteAsync(new ListUsersQuery(), TestData.Member));
    }

    [Fact]
    public async Task Eliminar_usuario_inexistente_lanza_no_encontrado() =>
        await Assert.ThrowsAsync<UserNotFoundException>(() =>
            new DeleteUserService(_users).ExecuteAsync(new DeleteUserCommand(Guid.NewGuid()), TestData.Admin));
}
