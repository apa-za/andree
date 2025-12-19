using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Aggregates;

namespace SoundWave.Platform.u202316353.ListenRecords.Infrastructure.Persistence.EFC.Configuration;

public class PlayerStateConfiguration : IEntityTypeConfiguration<PlayerState>
{
    public void Configure(EntityTypeBuilder<PlayerState> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired();
    }
}