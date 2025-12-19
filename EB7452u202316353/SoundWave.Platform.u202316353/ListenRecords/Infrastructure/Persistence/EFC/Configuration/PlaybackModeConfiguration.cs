using SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SoundWave.Platform.u202316353.ListenRecords.Infrastructure.Persistence.EFC.Configuration;

public class PlaybackModeConfiguration : IEntityTypeConfiguration<PlaybackMode>
{
    public void Configure(EntityTypeBuilder<PlaybackMode> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).IsRequired();
    }
}