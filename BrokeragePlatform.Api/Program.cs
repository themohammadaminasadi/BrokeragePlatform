using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using BrokeragePlatform.Api;
using BrokeragePlatform.Api.HealthChecks;
using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Infrastructure.Persistence.Contexts;
using BrokeragePlatform.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IInvestorService, InvestorService>();

builder.Services.AddHealthChecks()
    .AddCheck(
        "Sample",
        () => HealthCheckResult.Healthy("A healthy result."))
    .AddDbContextCheck<AppllicationDbContext>("Database");

builder.Services.AddDbContext<AppllicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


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

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";



builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://example.com",
                                              "http://www.contoso.com");
                      });
});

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


app.MapHealthChecks("/healthz");

app.UseCors(MyAllowSpecificOrigins);


app.UseHttpsRedirection();

app.UseAuthorization();




app.MapControllers();

app.Run();
