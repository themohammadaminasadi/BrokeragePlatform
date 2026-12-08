using BrokeragePlatform.Application;
using BrokeragePlatform.MarketSimulator.Api.Configurations;
using BrokeragePlatform.MarketSimulator.Api.Hubs;
using BrokeragePlatform.MarketSimulator.Api.SignalR;
using BrokeragePlatform.MarketSimulator.Application.Interfaces;
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices;
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices.ExternalServices;
using BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs;
using BrokeragePlatform.MarketSimulator.Infrastructure.ExternalServices;
using BrokeragePlatform.MarketSimulator.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.MarketSimulator.Infrastructure.Services;
using BrokeragePlatform.OMS.Infrastructure.ExternalServices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddDbContext<AppllicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICalendarApiClient, CalendarApiClient>();
builder.Services.AddScoped<ICalanderDayService, CalanderDayService>();
builder.Services.AddBackgroundJobs();
builder.Services.AddScoped<BrokeragePlatform.MarketSimulator.Application.Interfaces.ISymbolService,
    BrokeragePlatform.MarketSimulator.Infrastructure.Services.SymbolService>();

builder.Services.AddScoped<BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices.ExternalServices.ISymbolApiClient,
    BrokeragePlatform.MarketSimulator.Infrastructure.ExternalServices.SymbolService>();

builder.Services.AddScoped<
    BrokeragePlatform.MarketSimulator.Application.Interfaces.IMarketService,
    BrokeragePlatform.MarketSimulator.Infrastructure.Services.MarketService>();

builder.Services.AddScoped<MarketJobScheduler>();

builder.Services.AddApplication();

builder.Services.AddQuartzConfiguration();

builder.Services.AddSignalR();

builder.Services.AddScoped<
    IMarketDataPublisher,
    MarketDataPublisher>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

app.MapHub<MarketHub>("/hubs/market");

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
