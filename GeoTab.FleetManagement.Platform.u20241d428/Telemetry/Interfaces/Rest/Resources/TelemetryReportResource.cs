namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Resources;

/// <summary>
/// Resource representing a TelemetryReport exposed through the REST API.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public record TelemetryReportResource(
    int Id,
    int VehicleId,
    double Speed,
    double FuelLevel,
    DateTime RecordedAt
);