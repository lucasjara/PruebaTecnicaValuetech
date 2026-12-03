using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Regions.API.Middleware;
using Regions.Data.Database;
using Regions.Data.Interfaces;
using Regions.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors.Select(error => Translate(error.ErrorMessage)).ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Type = "https://httpstatuses.io/400",
            Title = "Error de validación",
            Detail = "Los datos enviados no son válidos.",
            Status = StatusCodes.Status400BadRequest
        };

        return new BadRequestObjectResult(problem);
    };
});

builder.Services.AddOptions<SqlOptions>()
    .Bind(builder.Configuration.GetSection(SqlOptions.SectionName))
    .Validate(options => !string.IsNullOrWhiteSpace(options.RegionsDatabase), "Connection string 'RegionsDatabase' is required.")
    .ValidateOnStart();

builder.Services.AddScoped(sp => new SqlConnectionFactory(
    sp.GetRequiredService<IOptions<SqlOptions>>().Value.RegionsDatabase));

builder.Services.AddScoped<IRegionRepository, RegionRepository>();
builder.Services.AddScoped<IDistrictRepository, DistrictRepository>();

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

static string Translate(string message)
{
    var match = System.Text.RegularExpressions.Regex.Match(
        message,
        "The field (\\w+) must be between (.+) and (.+)\\.");

    if (match.Success)
    {
        return $"El campo {match.Groups[1].Value} debe estar entre {match.Groups[2].Value} y {match.Groups[3].Value}.";
    }

    return message;
}
