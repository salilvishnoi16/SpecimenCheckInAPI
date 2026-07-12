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

// Add services to the container.

builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseInMemoryDatabase("SpecimenCheckInDB");
});
builder.Services.AddScoped<
    IManifestRepository,
    ManifestRepository>();

builder.Services.AddScoped<
    IManifestService,
    ManifestService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin()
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

    if (!context.Labs.Any())
    {
        // Labs
        context.Labs.AddRange(
            new Lab
            {
                Id = 1,
                Name = "Lab A"
            },
            new Lab
            {
                Id = 2,
                Name = "Lab B"
            });

        // Manifests
        context.Manifests.AddRange(
            new Manifest
            {
                Id = 1,
                LabId = 1,
                Code = "MF-1001",
                Status = ManifestStatus.Open,
                SentAt = DateTime.Now
            },
            new Manifest
            {
                Id = 2,
                LabId = 1,
                Code = "MF-1002",
                Status = ManifestStatus.Open,
                SentAt = DateTime.Now
            },
            new Manifest
            {
                Id = 3,
                LabId = 2,
                Code = "MF-2001",
                Status = ManifestStatus.Open,
                SentAt = DateTime.Now
            });

        // Specimens
        context.Specimens.AddRange(
            new Specimen
            {
                Id = 1,
                ManifestId = 1,
                Code = "SP-001",
                Patient = "John Doe",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = 2,
                ManifestId = 1,
                Code = "SP-002",
                Patient = "Jane Doe",
                Status = SpecimenStatus.Pending
            },
            new Specimen
            {
                Id = 3,
                ManifestId = 2,
                Code = "SP-003",
                Patient = "Alex Smith",
                Status = SpecimenStatus.Pending
            }
        );

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.UseMiddleware<TenantMiddleware>();

app.MapControllers();

app.Run();
