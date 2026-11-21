
using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices;
using BrokeragePlatform.MarketSimulator.Infrastructure.BackgroundJobs;
using BrokeragePlatform.MarketSimulator.Infrastructure.ExternalServices;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ICalendarApiClient, CalendarApiClient>();
builder.Services.AddBackgroundJobs();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
