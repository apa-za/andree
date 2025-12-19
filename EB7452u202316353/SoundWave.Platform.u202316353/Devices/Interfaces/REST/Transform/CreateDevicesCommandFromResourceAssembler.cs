using SoundWave.Platform.u202316353.Devices.Domain.Model.Commands;

namespace SoundWave.Platform.u202316353.Devices.Interfaces.REST.Transform;

public static class CreateDevicesCommandFromResourceAssembler
{
    public static CreateDevicesCommand ToCommandFromResource(CreateDevicesCommand resource)
    {
        return new CreateDevicesCommand(
            resource.FingerPrint,
            resource.ProfileId,
            resource.PreferredBitrateKbps
        );
    }
}