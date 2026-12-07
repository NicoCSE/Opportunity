using Cortex.Mediator;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.CommandServices;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.OutboundServices.ACL;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Commands;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Events;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.CommandServices;

/// <summary>
/// Command service implementation for registering TelemetryReport aggregates.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
public class TelemetryReportCommandService(
    ITelemetryReportRepository telemetryReportRepository,
    ExternalFleetService externalFleetService,
    IUnitOfWork unitOfWork,
    IMediator mediator) : ITelemetryReportCommandService
{
    public async Task<TelemetryReport> Handle(CreateTelemetryReportCommand command)
    {
        var vehicleExists = await externalFleetService.ExistsVehicleByIdAsync(command.VehicleId);
        if (!vehicleExists)
            throw new KeyNotFoundException($"Vehicle with ID {command.VehicleId} was not found.");

        var report = new TelemetryReport(command);
        await telemetryReportRepository.AddAsync(report);
        await unitOfWork.CompleteAsync();

        
        await mediator.PublishAsync(new TelemetryReportCreatedEvent(report.VehicleId, report.Id));

        return report;
    }
}