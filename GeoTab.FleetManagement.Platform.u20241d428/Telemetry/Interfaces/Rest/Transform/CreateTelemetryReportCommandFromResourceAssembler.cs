using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Commands;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Resources;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Transform;

/// <summary>
/// Assembler to transform a CreateTelemetryReportResource into a CreateTelemetryReportCommand.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public static class CreateTelemetryReportCommandFromResourceAssembler
{
    public static CreateTelemetryReportCommand ToCommandFromResource(CreateTelemetryReportResource resource) =>
        new(
            resource.VehicleId,
            resource.Speed,
            resource.FuelLevel,
            resource.RecordedAt
        );
}