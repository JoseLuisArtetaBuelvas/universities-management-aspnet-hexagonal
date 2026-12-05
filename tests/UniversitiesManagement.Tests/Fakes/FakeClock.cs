using UniversitiesManagement.Domain.Ports.Out;

namespace UniversitiesManagement.Tests.Fakes;

public sealed class FakeClock : IClockPort
{
    public DateTime UtcNow { get; set; } = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
}
