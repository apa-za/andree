using SoundWave.Platform.u202316353.Devices.Domain.Model.Commands;
using SoundWave.Platform.u202316353.Devices.Domain.Repositories;
using SoundWave.Platform.u202316353.Devices.Domain.Services;
using SoundWave.Platform.u202316353.Shared.Domain.Repositories;

namespace SoundWave.Platform.u202316353.Devices.Application.Internal.CommandServices;

public class DevicesCommandServices(IDevicesRepository devicesRepository, IUnitOfWork unitOfWork) : IDevicesCommandService
{
    public async Task<Domain.Model.Aggregates.Devices?> Handle(CreateDevicesCommand command)
    {

        if (await devicesRepository.ExistsByFingerprint(command.FingerPrint))
        {
            throw new Exception("Device with the same fingerprint already exists");
        }
        
        var device = new Domain.Model.Aggregates.Devices(command);

        try
        {
            await devicesRepository.AddAsync(device);
            await unitOfWork.CompleteAsync();
            return device;
        }
        
        catch (Exception e)
        {
            Console.WriteLine($"An error occured while creating the Device: {e.Message}");
            throw;
        }
    }
}