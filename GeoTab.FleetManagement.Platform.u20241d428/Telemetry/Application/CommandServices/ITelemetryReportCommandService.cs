using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Commands;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.CommandServices;

/// <summary>
/// Command service contract for TelemetryReport write operations.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public interface ITelemetryReportCommandService
{
    Task<TelemetryReport> Handle(CreateTelemetryReportCommand command);
}