using System.Net.Mime;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.CommandServices;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Resources;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;

namespace GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Interfaces.REST;

/// <summary>
/// REST controller for registering vehicle telemetry reports.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class TelemetryReportsController(ITelemetryReportCommandService telemetryReportCommandService) : ControllerBase
{
    /// <summary>
    /// Registers a new telemetry report for an existing vehicle.
    /// </summary>
    /// <param name="resource">The telemetry report payload.</param>
    /// <returns>The newly created telemetry report resource.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TelemetryReportResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateTelemetryReport([FromBody] CreateTelemetryReportResource resource)
    {
        var command = CreateTelemetryReportCommandFromResourceAssembler.ToCommandFromResource(resource);
        var report = await telemetryReportCommandService.Handle(command);
        var reportResource = TelemetryReportResourceFromEntityAssembler.ToResourceFromEntity(report);
        return StatusCode(StatusCodes.Status201Created, reportResource);
    }
}