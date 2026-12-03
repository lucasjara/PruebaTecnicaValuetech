using Microsoft.Extensions.Options;
using Regions.API.Middleware;
using Regions.Data.Database;
using Regions.Data.Interfaces;
using Regions.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
