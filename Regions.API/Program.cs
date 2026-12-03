using Microsoft.Extensions.Options;
using Regions.API.Middleware;
using Regions.Data.Database;
using Regions.Data.Interfaces;
using Regions.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddOptions<SqlOptions>()
    .Bind(builder.Configuration.GetSection(SqlOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.RegionsDatabase), "Connection string 'RegionsDatabase' is required.")
    .ValidateOnStart();

builder.Services.AddScoped(sp => new SqlConnectionFactory(
    sp.GetRequiredService<IOptions<SqlOptions>>().Value.RegionsDatabase));

builder.Services.AddScoped<IRegionRepository, RegionRepository>();
builder.Services.AddScoped<ICommuneRepository, CommuneRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
