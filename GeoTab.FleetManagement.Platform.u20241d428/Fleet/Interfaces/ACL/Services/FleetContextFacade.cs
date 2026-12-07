using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.ACL.Services;

/// <summary>
/// Implementation of the Fleet ACL facade for cross-context communication.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class FleetContextFacade(
    IVehicleRepository vehicleRepository,
    IUnitOfWork unitOfWork) : IFleetContextFacade
{
    public async Task<bool> ExistsVehicleByIdAsync(int vehicleId)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(vehicleId);
        return vehicle is not null;
    }

    public async Task UpdateVehicleLastReportIdAsync(int vehicleId, int reportId)
    {
        var vehicle = await vehicleRepository.FindByIdAsync(vehicleId);
        if (vehicle is null) return;

        vehicle.UpdateLastReportId(reportId);
        vehicleRepository.Update(vehicle);
        await unitOfWork.CompleteAsync();
    }
}