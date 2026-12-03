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

    public async Task<IReadOnlyList<Region>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing {Procedure}.", GetAllProcedure);

        try
        {
            var regions = new List<Region>();

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(GetAllProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var regionIdOrdinal = reader.GetOrdinal("RegionId");
            var nameOrdinal = reader.GetOrdinal("Name");

            while (await reader.ReadAsync(cancellationToken))
            {
                regions.Add(new Region
                {
                    RegionId = reader.GetInt32(regionIdOrdinal),
                    Name = reader.IsDBNull(nameOrdinal) ? string.Empty : reader.GetString(nameOrdinal)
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

    public async Task<Region?> GetByIdAsync(int regionId, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));

        _logger.LogInformation("Executing {Procedure} for region {RegionId}.", GetByIdProcedure, regionId);

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(GetByIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                var regionIdOrdinal = reader.GetOrdinal("RegionId");
                var nameOrdinal = reader.GetOrdinal("Name");

                return new Region
                {
                    RegionId = reader.GetInt32(regionIdOrdinal),
                    Name = reader.IsDBNull(nameOrdinal) ? string.Empty : reader.GetString(nameOrdinal)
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