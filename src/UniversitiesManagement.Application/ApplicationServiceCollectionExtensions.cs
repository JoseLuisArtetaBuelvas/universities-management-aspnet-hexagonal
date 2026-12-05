using Microsoft.Extensions.DependencyInjection;
using UniversitiesManagement.Application.Ports.In;
using UniversitiesManagement.Application.Services.Auth;
using UniversitiesManagement.Application.Services.Universities;
using UniversitiesManagement.Application.Services.Users;

namespace UniversitiesManagement.Application;

/// <summary>Registra cada puerto de entrada con el servicio que lo implementa.</summary>
public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILoginUseCase, LoginService>();
        services.AddScoped<IRegisterUserUseCase, RegisterUserService>();

        services.AddScoped<ICreateUserUseCase, CreateUserService>();
        services.AddScoped<IGetUserByIdUseCase, GetUserByIdService>();
        services.AddScoped<IListUsersUseCase, ListUsersService>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserService>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserService>();

        services.AddScoped<ICreateUniversityUseCase, CreateUniversityService>();
        services.AddScoped<IGetUniversityByIdUseCase, GetUniversityByIdService>();
        services.AddScoped<IListUniversitiesUseCase, ListUniversitiesService>();
        services.AddScoped<IUpdateUniversityUseCase, UpdateUniversityService>();
        services.AddScoped<IDeleteUniversityUseCase, DeleteUniversityService>();
        return services;
    }
}
