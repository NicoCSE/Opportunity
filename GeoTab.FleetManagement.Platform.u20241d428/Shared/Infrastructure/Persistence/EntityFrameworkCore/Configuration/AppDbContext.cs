using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Apply audit timestamp interceptor for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     On creating the database model
    /// </summary>
    /// <remarks>
    ///     This method is used to create the database model for the application.
    /// </remarks>
    /// <param name="builder">
    ///     The model builder for the database context
    /// </param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
        builder.ApplyFleetConfiguration();
        builder.ApplyTelemetryConfiguration();
    }
}