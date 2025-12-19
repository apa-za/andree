using SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Aggregates;
using SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Commands;

namespace SoundWave.Platform.u202316353.ListenRecords.Domain.Services;

public interface IPlayerStateCommandService
{
    Task<PlayerState?> Handle(CreateIEPlaybackModeCommand command);
}