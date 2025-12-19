using SoundWave.Platform.u202316353.Devices.Domain.Model.Queries;
using SoundWave.Platform.u202316353.Devices.Domain.Repositories;
using SoundWave.Platform.u202316353.Devices.Domain.Services;

namespace SoundWave.Platform.u202316353.Devices.Application.Internal.QueryServices;

public class DevicesQueryService(IDevicesRepository devicesRepository) : IDevicesQueryService
{
  public async Task<Domain.Model.Aggregates.Devices?> Handle(GetDevicesIdQuery query)
  {
    return await devicesRepository.FindByIdAsync(query.Id);
  } 
}