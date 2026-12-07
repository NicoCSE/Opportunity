namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.REST.Resources;

/// <summary>
/// Resource representing a Vehicle exposed through the REST API.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public record VehicleResource(
    int Id,
    string VinNumber,
    string Model,
    DateOnly StartDate,
    DateOnly EndDate,
    string MaintenanceStatus,
    int? LastReportId
);