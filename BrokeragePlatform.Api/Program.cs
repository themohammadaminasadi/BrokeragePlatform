using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using BrokeragePlatform.Api;
using BrokeragePlatform.Api.Extensions;
using BrokeragePlatform.Api.HealthChecks;
using BrokeragePlatform.Api.SignalR;
using BrokeragePlatform.Application;
using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Application.Interfaces.Symbol;
using BrokeragePlatform.Infrastructure;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
builder.Services.AddSwaggerGen();

string ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                  throw new InvalidOperationException("Connection String 'DefaultConnection' not found");

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";



builder.Services
    .AddCors(MyAllowSpecificOrigins)
    .AddApplication()
    .AddInfrastructure(ConnectionString);


builder.Services.AddScoped<IInvestorService, InvestorService>();

builder.Services.AddHealthChecks()
    .AddCheck(
        "Sample",
        () => HealthCheckResult.Healthy("A healthy result."))
    .AddDbContextCheck<AppllicationDbContext>("Database");



builder.Services.AddHealthChecks();


builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1);
    options.ReportApiVersions = true;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version"));
}).AddMvc()
.AddApiExplorer( options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddHostedService<MarketHubConnection>();
builder.Services.AddScoped<ISymbolService , SymbolService>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    
    app.UseSwaggerUI(options =>
    {
        // سرویس پرووایدر را می‌گیریم
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        // برای هر نسخه یک Endpoint به منوی آبشاری سواگر اضافه می‌کنیم
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToUpperInvariant()
            );
        }
    });
}


//app.MapHealthChecks("/healthz");

app.MapHealthChecks("/healthz", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var result = new
        {
            status = report.Status.ToString(),

            checks = report.Entries.Select(x => new
            {
                name = x.Key,
                status = x.Value.Status.ToString(),
                description = x.Value.Description,
                exception = x.Value.Exception?.Message,
                duration = x.Value.Duration.TotalMilliseconds
            })
        };

        await System.Text.Json.JsonSerializer.SerializeAsync(
            context.Response.Body,
            result
        );
    }
});

app.UseCors(MyAllowSpecificOrigins);


app.UseHttpsRedirection();

app.UseAuthentication(); // Who are you? (IdentityServer)
app.UseAuthorization(); // Are you allowed? (IdentityServer)





app.MapControllers();

app.Run();
