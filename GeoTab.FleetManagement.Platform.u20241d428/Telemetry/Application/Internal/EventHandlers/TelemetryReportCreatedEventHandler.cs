using GeoTab.FleetManagement.Platform.u20241d428.Shared.Application.Internal.EventHandlers;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.OutboundServices.ACL;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Events;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.EventHandlers;

/// <summary>
/// Handles TelemetryReportCreatedEvent by updating the vehicle's LastReportId via ACL.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class TelemetryReportCreatedEventHandler(ExternalFleetService externalFleetService)
    : IEventHandler<TelemetryReportCreatedEvent>
{
    public async Task HandleAsync(TelemetryReportCreatedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await externalFleetService.UpdateVehicleLastReportIdAsync(domainEvent.VehicleId, domainEvent.ReportId);
    }

    public async Task Handle(TelemetryReportCreatedEvent notification, CancellationToken cancellationToken)
    {
        await externalFleetService.UpdateVehicleLastReportIdAsync(notification.VehicleId, notification.ReportId);
    }
}