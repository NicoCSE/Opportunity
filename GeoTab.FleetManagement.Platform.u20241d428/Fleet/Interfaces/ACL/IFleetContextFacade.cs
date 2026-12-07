namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.ACL;

/// <summary>
/// Anti-Corruption Layer facade contract exposed by the Fleet bounded context.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public interface IFleetContextFacade
{
    Task<bool> ExistsVehicleByIdAsync(int vehicleId);
    Task UpdateVehicleLastReportIdAsync(int vehicleId, int reportId);
}