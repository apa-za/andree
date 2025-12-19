using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202316353.Devices.Application.Internal.CommandServices;
using SoundWave.Platform.u202316353.Devices.Application.Internal.QueryServices;
using SoundWave.Platform.u202316353.Devices.Domain.Repositories;
using SoundWave.Platform.u202316353.Devices.Domain.Services;
using SoundWave.Platform.u202316353.Devices.Infrastructure.Persistence.EFC.Repositories;
using SoundWave.Platform.u202316353.Devices.Interfaces.ACL;
using SoundWave.Platform.u202316353.Shared.Domain.Repositories;
using SoundWave.Platform.u202316353.Shared.Infrastructure.Interfaces.ASP.Configuration;
using SoundWave.Platform.u202316353.Shared.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202316353.Shared.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseRouteNamingConvention());
});


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (connectionString is null)
    throw new Exception("Connection string 'DefaultConnection' not found.");


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors();
});

// Shared Kernel
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Bounded Context: DEVICES
builder.Services.AddScoped<IDevicesRepository, DevicesRepository>();
builder.Services.AddScoped<IDevicesCommandService, DevicesCommandServices>();
builder.Services.AddScoped<IDevicesQueryService, DevicesQueryService>();

// Bounded Context: ListenRecords


builder.Services.AddScoped<IDevicesContextFacade>();

// Swagger (OpenAPI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations(); // Habilitar anotaciones como [SwaggerOperation]
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();