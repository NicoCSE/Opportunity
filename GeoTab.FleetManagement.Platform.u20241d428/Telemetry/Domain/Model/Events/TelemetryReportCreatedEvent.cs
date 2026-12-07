using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Model.Events;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Events;

/// <summary>
/// Domain event raised when a new telemetry report is registered for a vehicle.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public record TelemetryReportCreatedEvent(int VehicleId, int ReportId) : IEvent;