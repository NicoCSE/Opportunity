
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Queries;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Application.QueryServices;

/// <summary>
/// Query service contract for retrieving Vehicle aggregates.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public interface IVehicleQueryService
{
    Task<IEnumerable<Vehicle>> Handle(GetAllVehiclesQuery query);
}