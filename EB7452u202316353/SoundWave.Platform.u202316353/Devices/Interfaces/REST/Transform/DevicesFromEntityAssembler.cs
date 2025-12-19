using SoundWave.Platform.u202316353.Devices.Interfaces.REST.Resources;

namespace SoundWave.Platform.u202316353.Devices.Interfaces.REST.Transform;

public static class DevicesFromEntityAssembler
{
    public static DevicesResource ToResourceFromEntity(Domain.Model.Aggregates.Devices entity)
    {
        return new DevicesResource(
            entity.Id,
            entity.Fingerprint, 
            entity.ProfileId,
            entity.PreferredBitrateKbps
        );
    }
}