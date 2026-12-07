using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// Fluent API configuration extensions for the Fleet bounded context.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyFleetConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(v => v.VinNumber).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Model).IsRequired().HasMaxLength(100);
            entity.Property(v => v.LastReportId).IsRequired(false);

            // Propiedad calculada: NO se crea columna en MySQL
            entity.Ignore(v => v.MaintenanceStatus);

            // Value Object Period mapeado como columnas dentro de la tabla vehicles
            entity.OwnsOne(v => v.ActivePeriod, period =>
            {
                period.WithOwner().HasForeignKey("Id");
                period.Property(p => p.StartDate).HasColumnName("start_date")
                    .HasConversion(d => d.ToDateTime(TimeOnly.MinValue), dt => DateOnly.FromDateTime(dt))
                    .IsRequired();
                period.Property(p => p.EndDate)
                    .HasConversion(d => d.ToDateTime(TimeOnly.MinValue), dt => DateOnly.FromDateTime(dt))
                    .HasColumnName("end_date").IsRequired();
            });
            
        });
    }
}