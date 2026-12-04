namespace UniversitiesManagement.Application.Dtos.Queries;

/// <summary>Consultar un usuario por id.</summary>
public sealed record GetUserByIdQuery(Guid Id);

/// <summary>Listar todos los usuarios.</summary>
public sealed record ListUsersQuery;
