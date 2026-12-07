using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Resources;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Transform;

/// <summary>
/// Assembler to transform a TelemetryReport aggregate into a TelemetryReportResource.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public static class TelemetryReportResourceFromEntityAssembler
{
    public static TelemetryReportResource ToResourceFromEntity(TelemetryReport entity) =>
        new(
            entity.Id,
            entity.VehicleId,
            entity.Speed,
            entity.FuelLevel,
            entity.RecordedAt
        );
}