using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.ACL;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.OutboundServices.ACL;

/// <summary>
/// Outbound ACL service to communicate with the Fleet bounded context.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class ExternalFleetService(IFleetContextFacade fleetContextFacade)
{
    public async Task<bool> ExistsVehicleByIdAsync(int vehicleId)
    {
        return await fleetContextFacade.ExistsVehicleByIdAsync(vehicleId);
    }

    public async Task UpdateVehicleLastReportIdAsync(int vehicleId, int reportId)
    {
        await fleetContextFacade.UpdateVehicleLastReportIdAsync(vehicleId, reportId);
    }
}