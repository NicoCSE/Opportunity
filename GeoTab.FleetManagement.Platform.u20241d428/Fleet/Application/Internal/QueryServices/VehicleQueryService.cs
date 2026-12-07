using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Queries;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Application.Internal.QueryServices;

/// <summary>
/// Query service implementation for Vehicle read operations.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class VehicleQueryService(IVehicleRepository vehicleRepository) : IVehicleQueryService
{
    public async Task<IEnumerable<Vehicle>> Handle(GetAllVehiclesQuery query)
    {
        return await vehicleRepository.ListAsync();
    }
}
