using Regions.Data.Database;
using Regions.Data.Interfaces;
using Regions.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped(sp => new SqlConnectionFactory(
    builder.Configuration.GetConnectionString("RegionsDatabase")
        ?? throw new InvalidOperationException("Connection string 'RegionsDatabase' was not found in configuration.")));

builder.Services.AddScoped<IRegionRepository, RegionRepository>();
builder.Services.AddScoped<ICommuneRepository, CommuneRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
