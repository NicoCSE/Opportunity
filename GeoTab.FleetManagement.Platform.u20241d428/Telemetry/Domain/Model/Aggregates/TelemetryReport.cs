using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Model.Aggregates.Internal;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Commands;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Events;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Aggregates;

/// <summary>
/// Aggregate root representing a telemetry reading reported by a fleet vehicle.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class TelemetryReport : AggregateRoot
{
    public int Id { get; private set; }
    public int VehicleId { get; private set; }
    public double Speed { get; private set; }
    public double FuelLevel { get; private set; }
    public DateTime RecordedAt { get; private set; }

    protected TelemetryReport() { }

    public TelemetryReport(CreateTelemetryReportCommand command)
    {
        if (command.VehicleId <= 0)
            throw new ArgumentException("VehicleId must be greater than zero.");
        if (command.Speed < 0)
            throw new ArgumentException("Speed cannot be negative.");
        if (command.FuelLevel is < 0 or > 100)
            throw new ArgumentException("FuelLevel must be between 0 and 100.");

        VehicleId = command.VehicleId;
        Speed = command.Speed;
        FuelLevel = command.FuelLevel;
        RecordedAt = command.RecordedAt;
    }

    public void NotifyCreated()
    {
        AddDomainEvent(new TelemetryReportCreatedEvent(VehicleId, Id));
    }
}