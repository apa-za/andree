namespace SoundWave.Platform.u202316353.Devices.Domain.Model.Commands;

public record CreateDevicesCommand(
    string FingerPrint,
    int ProfileId,
    int PreferredBitrateKbps
    );