using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// EF Core repository implementation for the TelemetryReport aggregate root.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class TelemetryReportRepository(AppDbContext context)
    : BaseRepository<TelemetryReport>(context), ITelemetryReportRepository
{
}