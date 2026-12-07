using Cortex.Mediator.DependencyInjection;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Application.Internal.QueryServices;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Model.ValueObjects;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.ACL;
using GeoTab.FleetManagement.Platform.u20241d428.Fleet.Interfaces.ACL.Services;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Application.Internal.EventHandlers;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.CommandServices;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.CommandServices;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.EventHandlers;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Application.Internal.OutboundServices.ACL;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Model.Events;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u20241d428.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers + rutas en kebab-case (/api/v1/telemetry-reports)
builder.Services.AddControllers(options =>
    options.Conventions.Add(new KebabCaseRouteNamingConvention()));

// 2. Localización (i18n)
builder.Services.AddLocalization();

// 3. OpenAPI nativo (.NET 10)
builder.Services.AddOpenApi();

// 4. Base de datos MySQL + DispatchDomainEventsInterceptor
// (AuditableEntityInterceptor ya se agrega en tu AppDbContext.OnConfiguring)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddScoped<DispatchDomainEventsInterceptor>();
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    options.UseMySQL(connectionString)
           .AddInterceptors(sp.GetRequiredService<DispatchDomainEventsInterceptor>());
    // Aquí agregaremos UseAsyncSeeding en la Fase 2 (Fleet)
});

// 5. Shared Dependency Injection
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 6. Cortex.Mediator (para Domain Events)
builder.Services.AddCortexMediator(
    [typeof(Program)]
);

// --- Aquí registraremos Fleet y Telemetry en las siguientes fases ---
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    options.UseMySQL(connectionString)
        .AddInterceptors(sp.GetRequiredService<DispatchDomainEventsInterceptor>())
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            var vehicles = context.Set<Vehicle>();
            if (!await vehicles.AnyAsync(cancellationToken))
            {
                await vehicles.AddRangeAsync(
                [
                    new Vehicle("VIN-10001", "Truck-A", new Period(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31))),
                    new Vehicle("VIN-10002", "Van-B",   new Period(new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 15))),
                    new Vehicle("VIN-10003", "Sedan-C", new Period(new DateOnly(2026, 2, 1), new DateOnly(2027, 2, 1))),
                    new Vehicle("VIN-10004", "Truck-D", new Period(new DateOnly(2026, 3, 15), new DateOnly(2029, 3, 15))),
                    new Vehicle("VIN-10005", "Van-E",   new Period(new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10)))
                ], cancellationToken);

                await context.SaveChangesAsync(cancellationToken);
            }
        });
});

// Fleet Bounded Context DI
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleQueryService, VehicleQueryService>();

//This is for the ACL Facade in Fleet (not obligatory for first bounded context execution)
builder.Services.AddScoped<IFleetContextFacade, FleetContextFacade>();

// Telemetry Bounded Context DI
builder.Services.AddScoped<ITelemetryReportRepository, TelemetryReportRepository>();
builder.Services.AddScoped<ExternalFleetService>();
builder.Services.AddScoped<ITelemetryReportCommandService, TelemetryReportCommandService>();
builder.Services.AddScoped<IEventHandler<TelemetryReportCreatedEvent>, TelemetryReportCreatedEventHandler>();

var app = builder.Build();

// 7. Asegurar creación de la base de datos al iniciar
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}

// 8. Middleware de localización (EN por defecto, soporta EN-US, ES, ES-PE)
var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
app.UseRequestLocalization(new RequestLocalizationOptions() 
    .SetDefaultCulture("en")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

// 9. Middleware global de excepciones (de Shared)
app.UseGlobalExceptionHandler();

// 10. OpenAPI + Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();