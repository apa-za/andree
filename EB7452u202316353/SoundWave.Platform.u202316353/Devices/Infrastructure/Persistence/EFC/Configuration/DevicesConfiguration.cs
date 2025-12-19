using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SoundWave.Platform.u202316353.Devices.Infrastructure.Persistence.EFC.Configuration;

public class DevicesConfiguration: IEntityTypeConfiguration<Domain.Model.Aggregates.Devices>
{
    public void Configure(EntityTypeBuilder<Domain.Model.Aggregates.Devices> builder)
    {
        
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.Fingerprint).IsRequired().HasMaxLength(128);

        builder.Property(d => d.ProfileId).IsRequired();

        builder.Property(d => d.PreferredBitrateKbps).IsRequired();

        builder.HasData(
            new Domain.Model.Aggregates.Devices(1, "IOS-IPHONE13PRO-67E0B52BDB67", 102 , 256),
            new Domain.Model.Aggregates.Devices(2, "ANDROID-PIXEL7-693D91E2AADC", 204, 320),
            new Domain.Model.Aggregates.Devices(3, "WEB-CHROME-37AA35CEE6C2", 303, 192),
            new Domain.Model.Aggregates.Devices(4, "DESKTOP-WIN11-FA8C71C2C479", 101, 320)
        );
    }
}