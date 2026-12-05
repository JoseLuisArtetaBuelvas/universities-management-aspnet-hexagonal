using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UniversitiesManagement.Domain.Enums;
using UniversitiesManagement.Domain.Models;
using UniversitiesManagement.Domain.Ports.Out;
using UniversitiesManagement.Domain.ValueObjects;
using UniversitiesManagement.Infrastructure.Adapters.Out.Security;
using UniversitiesManagement.Tests.Fakes;

namespace UniversitiesManagement.Tests.Api;

/// <summary>
/// Levanta la API completa en memoria: controladores, JWT, permisos y casos de uso reales. Solo
/// cambia el adaptador de persistencia por uno en memoria (eso permite la arquitectura hexagonal).
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin.pruebas@example.com";
    public const string AdminPassword = "AdminPruebas1";

    public InMemoryUserRepository Users { get; } = new();
    public InMemoryUniversityRepository Universities { get; } = new();

    public ApiFactory()
    {
        var hasher = new BCryptPasswordHasherAdapter();
        Users.SaveAsync(User.Create(new PersonName("Admin Pruebas"), new EmailAddress(AdminEmail),
            hasher.Hash(new PlainPassword(AdminPassword)), UserRole.ADMIN, DateTime.UtcNow)).Wait();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("JWT_SECRET", "clave-de-pruebas-de-integracion-0123456789");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IUserRepositoryPort>();
            services.RemoveAll<IUniversityRepositoryPort>();
            services.AddSingleton<IUserRepositoryPort>(Users);
            services.AddSingleton<IUniversityRepositoryPort>(Universities);
        });
    }
}
