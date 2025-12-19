namespace SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Commands;

public record CreateIEPlayerStateCommand(
    string Name,
    int DeviceId,
    int EPlaybackModeId
    );