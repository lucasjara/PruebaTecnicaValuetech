using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Regions.Data.Database;
using Regions.Data.Exceptions;
using Regions.Data.Interfaces;
using Regions.Data.Models;
using Regions.Data.Validation;

namespace Regions.Data.Repositories;

public sealed class DistrictRepository : IDistrictRepository
{
    private const string GetByRegionIdProcedure = "usp_District_GetByRegionId";
    private const string GetByIdProcedure = "usp_District_GetById";
    private const string UpdateProcedure = "usp_District_UpdateAdditionalInformation";

    private readonly SqlConnectionFactory _connectionFactory;
    private readonly ILogger<DistrictRepository> _logger;

    public DistrictRepository(SqlConnectionFactory connectionFactory, ILogger<DistrictRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<District>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));

        _logger.LogInformation("Executing {Procedure} for region {RegionId}.", GetByRegionIdProcedure, regionId);

        try
        {
            var Districts = new List<District>();

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(GetByRegionIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var DistrictIdOrdinal = reader.GetOrdinal("DistrictId");
            var regionIdOrdinal = reader.GetOrdinal("RegionId");
            var nameOrdinal = reader.GetOrdinal("Name");
            var additionalInformationOrdinal = reader.GetOrdinal("AdditionalInformation");

            while (await reader.ReadAsync(cancellationToken))
            {
                Districts.Add(MapDistrict(reader, DistrictIdOrdinal, regionIdOrdinal, nameOrdinal, additionalInformationOrdinal));
            }

            return Districts;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId}.", GetByRegionIdProcedure, regionId);
            throw new DataAccessException(GetByRegionIdProcedure, ex);
        }
    }

    public async Task<District?> GetByIdAsync(int regionId, int DistrictId, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));
        Guard.Positive(DistrictId, nameof(DistrictId));

        _logger.LogInformation("Executing {Procedure} for region {RegionId} and District {DistrictId}.", GetByIdProcedure, regionId, DistrictId);

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(GetByIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });
            command.Parameters.Add(new SqlParameter("@DistrictId", SqlDbType.Int) { Value = DistrictId });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                var DistrictIdOrdinal = reader.GetOrdinal("DistrictId");
                var regionIdOrdinal = reader.GetOrdinal("RegionId");
                var nameOrdinal = reader.GetOrdinal("Name");
                var additionalInformationOrdinal = reader.GetOrdinal("AdditionalInformation");

                return MapDistrict(reader, DistrictIdOrdinal, regionIdOrdinal, nameOrdinal, additionalInformationOrdinal);
            }

            return null;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId} and District {DistrictId}.", GetByIdProcedure, regionId, DistrictId);
            throw new DataAccessException(GetByIdProcedure, ex);
        }
    }

    public async Task<bool> UpdateAdditionalInformationAsync(int regionId, int DistrictId, string additionalInformation, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));
        Guard.Positive(DistrictId, nameof(DistrictId));
        Guard.NotNullOrWhiteSpace(additionalInformation, nameof(additionalInformation));
        Guard.ValidXml(additionalInformation, nameof(additionalInformation));

        _logger.LogInformation("Executing {Procedure} for region {RegionId} and District {DistrictId}.", UpdateProcedure, regionId, DistrictId);

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(UpdateProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });
            command.Parameters.Add(new SqlParameter("@DistrictId", SqlDbType.Int) { Value = DistrictId });
            command.Parameters.Add(new SqlParameter("@AdditionalInformation", SqlDbType.Xml) { Value = additionalInformation });

            var result = await command.ExecuteScalarAsync(cancellationToken);

            return result is not null && result is not DBNull && Convert.ToInt32(result) > 0;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId} and District {DistrictId}.", UpdateProcedure, regionId, DistrictId);
            throw new DataAccessException(UpdateProcedure, ex);
        }
    }

    private static District MapDistrict(
        SqlDataReader reader,
        int DistrictIdOrdinal,
        int regionIdOrdinal,
        int nameOrdinal,
        int additionalInformationOrdinal)
    {
        return new District
        {
            DistrictId = reader.GetInt32(DistrictIdOrdinal),
            RegionId = reader.GetInt32(regionIdOrdinal),
            Name = reader.IsDBNull(nameOrdinal) ? string.Empty : reader.GetString(nameOrdinal),
            AdditionalInformation = reader.IsDBNull(additionalInformationOrdinal) ? null : reader.GetString(additionalInformationOrdinal)
        };
    }
}