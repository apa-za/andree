using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Platform.u202316353.Devices.Domain.Model.Queries;
using SoundWave.Platform.u202316353.Devices.Domain.Services;
using SoundWave.Platform.u202316353.Devices.Interfaces.REST.Resources;
using SoundWave.Platform.u202316353.Devices.Interfaces.REST.Transform;
using Swashbuckle.AspNetCore.Annotations;

namespace SoundWave.Platform.u202316353.Devices.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Band Endpoints.")]
public class DevicesControllers(IDevicesCommandService devicesCommandService, IDevicesQueryService devicesQueryService): ControllerBase
{
    [HttpGet("{DeviceId:int}")]
    [SwaggerOperation(Summary = "Get Devices by Id.", Description = "Get Devices by Id.",
        OperationId = "GetDeviceById")]
    [SwaggerResponse(200, "The device was found and returned.", typeof(DevicesResource))]
    [SwaggerResponse(404, "The request is invalid.")]

    public async Task<IActionResult> GetDeviceById(int deviceId)
    {
        var getDevicesByIdQuery = new GetDevicesIdQuery(deviceId);
        var device = await devicesQueryService.Handle(getDevicesByIdQuery);
        if (device is null) return NotFound();
        var devicesResource = DevicesFromEntityAssembler.ToResourceFromEntity(device);
        return Ok(devicesResource);
    }
}