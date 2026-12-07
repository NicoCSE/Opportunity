using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// Fluent API configuration extensions for the Telemetry bounded context.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyTelemetryConfiguration(this ModelBuilder builder)
    {
        builder.Entity<TelemetryReport>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(r => r.VehicleId).IsRequired();
            entity.Property(r => r.Speed).IsRequired();
            entity.Property(r => r.FuelLevel).IsRequired();
            entity.Property(r => r.RecordedAt).IsRequired();
        });
    }
}