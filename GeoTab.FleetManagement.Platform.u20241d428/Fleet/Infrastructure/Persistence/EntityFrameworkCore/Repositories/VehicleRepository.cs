using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// EF Core repository implementation for the Vehicle aggregate root.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class VehicleRepository(AppDbContext context)
    : BaseRepository<Vehicle>(context), IVehicleRepository
{
}