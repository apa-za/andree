namespace SoundWave.Platform.u202316353.Devices.Interfaces.REST.Resources;

public record DevicesResource(
    int Id,
    string Fingerprint,
    int ProfileId,
    int PrederredBitrateKbps
    );