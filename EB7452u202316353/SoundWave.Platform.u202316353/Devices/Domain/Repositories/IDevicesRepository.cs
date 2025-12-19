using SoundWave.Platform.u202316353.Devices.Domain.Model.Aggregates;
using SoundWave.Platform.u202316353.Shared.Domain.Repositories;

namespace SoundWave.Platform.u202316353.Devices.Domain.Repositories;

public interface IDevicesRepository : IBaseRepository<Model.Aggregates.Devices>
{
    Task<bool> ExistsByFingerprint(string fingerprint);
    
    Task<Model.Aggregates.Devices?> FindByFingerprint(string fingerprint);

}