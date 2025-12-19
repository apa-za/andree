using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202316353.Devices.Domain.Repositories;
using SoundWave.Platform.u202316353.Shared.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202316353.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace SoundWave.Platform.u202316353.Devices.Infrastructure.Persistence.EFC.Repositories;

public class DevicesRepository(AppDbContext context) : BaseRepository<Domain.Model.Aggregates.Devices>(context), IDevicesRepository
{
    
    public async Task<bool> ExistsByFingerprint(string fingerprint)
    {
        return await Context.Set<Domain.Model.Aggregates.Devices>()
            .AnyAsync(d => d.Fingerprint == fingerprint);
    }

    public async Task<Domain.Model.Aggregates.Devices?> FindByFingerprint(string fingerprint)
    {
        return await Context.Set<Domain.Model.Aggregates.Devices>().FirstOrDefaultAsync(d => d.Fingerprint == fingerprint);
    }
    
}