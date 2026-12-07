using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.REST.Resources;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.REST.Transform;

/// <summary>
/// Assembler to transform a Vehicle aggregate into a VehicleResource.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public static class VehicleResourceFromEntityAssembler
{
    public static VehicleResource ToResourceFromEntity(Vehicle entity) =>
        new(
            entity.Id,
            entity.VinNumber,
            entity.Model,
            entity.ActivePeriod.StartDate,
            entity.ActivePeriod.EndDate,
            entity.MaintenanceStatus,
            entity.LastReportId
        );
}