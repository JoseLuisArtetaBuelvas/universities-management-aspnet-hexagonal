namespace UniversitiesManagement.Domain.Ports.Out;

/// <summary>Fecha y hora actual en UTC. Permite fijar el tiempo en las pruebas.</summary>
public interface IClockPort
{
    DateTime UtcNow { get; }
}
