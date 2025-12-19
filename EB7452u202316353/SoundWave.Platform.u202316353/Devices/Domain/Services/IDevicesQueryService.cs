using SoundWave.Platform.u202316353.Devices.Domain.Model.Queries;
namespace SoundWave.Platform.u202316353.Devices.Domain.Services;

public interface IDevicesQueryService
{
    Task<Model.Aggregates.Devices?> Handle(GetDevicesIdQuery query);
}