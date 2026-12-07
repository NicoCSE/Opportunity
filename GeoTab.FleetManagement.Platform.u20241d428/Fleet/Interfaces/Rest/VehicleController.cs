using System.Net.Mime;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Queries;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.REST.Resources;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;

namespace GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.REST;

/// <summary>
/// REST controller for managing Fleet vehicles.
/// </summary>
/// <remarks>Tu Nombre y Apellido</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class VehiclesController(IVehicleQueryService vehicleQueryService) : ControllerBase
{
    /// <summary>
    /// Retrieves all vehicles registered in the fleet.
    /// </summary>
    /// <returns>A list of vehicles with their computed maintenance status.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VehicleResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllVehicles()
    {
        var vehicles = await vehicleQueryService.Handle(new GetAllVehiclesQuery());
        var resources = vehicles.Select(VehicleResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
}