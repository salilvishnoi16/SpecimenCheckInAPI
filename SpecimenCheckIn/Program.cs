using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SpecimenCheckIn.API.MiddleWare;
using SpecimenCheckIn.Business;
using SpecimenCheckIn.Data;
using SpecimenCheckIn.Data.DBContext;
using SpecimenCheckIn.Data.Entities;
using SpecimenCheckIn.Repository.Interface;
using SpecimenCheckIn.Repository.Repository;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

var connectionString =
    builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=specimencheckin.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<IManifestRepository, ManifestRepository>();
builder.Services.AddScoped<IManifestService, ManifestService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("LabId", new OpenApiSecurityScheme
    {
        Name = "X-Lab-Id",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Tenant Lab Id"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "LabId"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    context.Database.Migrate();
    SeedData.EnsureSeeded(context);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("AllowReactApp");
app.UseMiddleware<TenantMiddleware>();

app.MapControllers();

app.Run();

public partial class Program { }
