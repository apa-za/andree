namespace SoundWave.Platform.u202316353.Devices.Interfaces.REST.Resources;

public record CreateDevicesResource(
    string Fingerprint,
    int ProfileId,
    int PrederredBitrateKbps
    );