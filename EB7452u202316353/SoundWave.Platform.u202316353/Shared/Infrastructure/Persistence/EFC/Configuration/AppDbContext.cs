using ACME.LearningCenterPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202316353.Devices.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202316353.ListenRecords.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202316353.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace SoundWave.Platform.u202316353.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
   /// <summary>
   ///     On configuring the database context
   /// </summary>
   /// <remarks>
   ///     This method is used to configure the database context.
   ///     It also adds the created and updated date interceptor to the database context.
   /// </remarks>
   /// <param name="builder">
   ///     The option builder for the database context
   /// </param>
   protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

   /// <summary>
   ///     On creating the database model
   /// </summary>
   /// <remarks>
   ///     This method is used to create the database model for the application.
   /// </remarks>
   /// <param name="builder">
   ///     The model builder for the database context
   /// </param>
   protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Bounded Context
        builder.ApplyConfiguration(new DevicesConfiguration());
        builder.ApplyConfiguration(new PlaybackModeConfiguration());
        builder.ApplyConfiguration(new PlayerStateConfiguration());
        
        
        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}