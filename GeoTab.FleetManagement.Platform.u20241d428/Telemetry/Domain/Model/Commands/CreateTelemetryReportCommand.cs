namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Commands;

/// <summary>
/// Command to register a new telemetry report.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public record CreateTelemetryReportCommand(
    int VehicleId,
    double Speed,
    double FuelLevel,
    DateTime RecordedAt
);