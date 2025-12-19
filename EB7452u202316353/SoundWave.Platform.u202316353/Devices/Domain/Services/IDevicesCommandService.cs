using SoundWave.Platform.u202316353.Devices.Domain.Model.Commands;

namespace SoundWave.Platform.u202316353.Devices.Domain.Services;

public interface IDevicesCommandService
{
    Task<Model.Aggregates.Devices?> Handle(CreateDevicesCommand command);
}