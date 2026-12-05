using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Infrastructure.Adapters.Out.Clock;

/// <summary>Reloj real del sistema en UTC.</summary>
public sealed class SystemClockAdapter : IClockPort
{
    public DateTime UtcNow => DateTime.UtcNow;
}
