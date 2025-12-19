using System.ComponentModel.Design;
using System.Configuration;
using SoundWave.Platform.u202316353.Devices.Domain.Model.Commands;

namespace SoundWave.Platform.u202316353.Devices.Domain.Model.Aggregates;

public class Devices
{
    public int Id { get; private set; }
    public string Fingerprint { get; private set; }
    public int  ProfileId { get; private set; }
    public int PreferredBitrateKbps { get; private set; }

    public DateTime createdAt { get; private set; }
    public DateTime updatedAt { get; private set; }
    
    protected Devices()
    {
        Fingerprint = string.Empty;
    }

    public Devices(int id, string fingerprint, int profileId, int preferredBitrateKbps)
    {
        Id = id;
        Fingerprint = fingerprint;
        ProfileId = profileId;
        PreferredBitrateKbps = preferredBitrateKbps;
    }

    public Devices(CreateDevicesCommand command)
    {
        Fingerprint = command.FingerPrint;
        ProfileId = command.ProfileId;
        PreferredBitrateKbps = command.PreferredBitrateKbps;
    }
    
}