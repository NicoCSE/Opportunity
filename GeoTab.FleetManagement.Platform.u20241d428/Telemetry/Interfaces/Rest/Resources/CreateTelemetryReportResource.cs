namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Resources;

/// <summary>
/// Resource payload required to register a new telemetry report.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public record CreateTelemetryReportResource(
    int VehicleId,
    double Speed,
    double FuelLevel,
    DateTime RecordedAt
);