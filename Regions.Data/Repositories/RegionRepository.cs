using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Regions.Data.Database;
using Regions.Data.Exceptions;
using Regions.Data.Interfaces;
using Regions.Data.Models;
using Regions.Data.Validation;

namespace Regions.Data.Repositories;

public sealed class RegionRepository : IRegionRepository
{
    private const string GetAllProcedure = "usp_Region_GetAll";
    private const string GetByIdProcedure = "usp_Region_GetById";

    private readonly SqlConnectionFactory _connectionFactory;
    private readonly ILogger<RegionRepository> _logger;

    public RegionRepository(SqlConnectionFactory connectionFactory, ILogger<RegionRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Region>> GetAllAsync()
    {
        _logger.LogInformation("Executing {Procedure}.", GetAllProcedure);

        try
        {
            var regions = new List<Region>();

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new SqlCommand(GetAllProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                regions.Add(new Region
                {
                    RegionId = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }

            return regions;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure}.", GetAllProcedure);
            throw new DataAccessException(GetAllProcedure, ex);
        }
    }

    public async Task<Region?> GetByIdAsync(int regionId)
    {
        Guard.Positive(regionId, nameof(regionId));

        _logger.LogInformation("Executing {Procedure} for region {RegionId}.", GetByIdProcedure, regionId);

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new SqlCommand(GetByIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Region
                {
                    RegionId = reader.GetInt32(0),
                    Name = reader.GetString(1)
                };
            }

            return null;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId}.", GetByIdProcedure, regionId);
            throw new DataAccessException(GetByIdProcedure, ex);
        }
    }
}