namespace SoundWave.Platform.u202316353.Devices.Interfaces.ACL;

public interface IDevicesContextFacade
{
    Task<bool> ExistsDeviceByIdAsync(int deviceId);
}