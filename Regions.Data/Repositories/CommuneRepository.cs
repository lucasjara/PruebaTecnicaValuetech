using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Regions.Data.Database;
using Regions.Data.Exceptions;
using Regions.Data.Interfaces;
using Regions.Data.Models;
using Regions.Data.Validation;

namespace Regions.Data.Repositories;

public sealed class CommuneRepository : ICommuneRepository
{
    private const string GetByRegionIdProcedure = "usp_Commune_GetByRegionId";
    private const string GetByIdProcedure = "usp_Commune_GetById";
    private const string UpdateProcedure = "usp_Commune_UpdateAdditionalInformation";

    private readonly SqlConnectionFactory _connectionFactory;
    private readonly ILogger<CommuneRepository> _logger;

    public CommuneRepository(SqlConnectionFactory connectionFactory, ILogger<CommuneRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Commune>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));

        _logger.LogInformation("Executing {Procedure} for region {RegionId}.", GetByRegionIdProcedure, regionId);

        try
        {
            var communes = new List<Commune>();

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(GetByRegionIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var communeIdOrdinal = reader.GetOrdinal("CommuneId");
            var regionIdOrdinal = reader.GetOrdinal("RegionId");
            var nameOrdinal = reader.GetOrdinal("Name");
            var additionalInformationOrdinal = reader.GetOrdinal("AdditionalInformation");

            while (await reader.ReadAsync(cancellationToken))
            {
                communes.Add(MapCommune(reader, communeIdOrdinal, regionIdOrdinal, nameOrdinal, additionalInformationOrdinal));
            }

            return communes;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId}.", GetByRegionIdProcedure, regionId);
            throw new DataAccessException(GetByRegionIdProcedure, ex);
        }
    }

    public async Task<Commune?> GetByIdAsync(int regionId, int communeId, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));
        Guard.Positive(communeId, nameof(communeId));

        _logger.LogInformation("Executing {Procedure} for region {RegionId} and commune {CommuneId}.", GetByIdProcedure, regionId, communeId);

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(GetByIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });
            command.Parameters.Add(new SqlParameter("@CommuneId", SqlDbType.Int) { Value = communeId });

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                var communeIdOrdinal = reader.GetOrdinal("CommuneId");
                var regionIdOrdinal = reader.GetOrdinal("RegionId");
                var nameOrdinal = reader.GetOrdinal("Name");
                var additionalInformationOrdinal = reader.GetOrdinal("AdditionalInformation");

                return MapCommune(reader, communeIdOrdinal, regionIdOrdinal, nameOrdinal, additionalInformationOrdinal);
            }

            return null;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId} and commune {CommuneId}.", GetByIdProcedure, regionId, communeId);
            throw new DataAccessException(GetByIdProcedure, ex);
        }
    }

    public async Task<bool> UpdateAdditionalInformationAsync(int regionId, int communeId, string additionalInformation, CancellationToken cancellationToken = default)
    {
        Guard.Positive(regionId, nameof(regionId));
        Guard.Positive(communeId, nameof(communeId));
        Guard.NotNullOrWhiteSpace(additionalInformation, nameof(additionalInformation));
        Guard.ValidXml(additionalInformation, nameof(additionalInformation));

        _logger.LogInformation("Executing {Procedure} for region {RegionId} and commune {CommuneId}.", UpdateProcedure, regionId, communeId);

        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var command = new SqlCommand(UpdateProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });
            command.Parameters.Add(new SqlParameter("@CommuneId", SqlDbType.Int) { Value = communeId });
            command.Parameters.Add(new SqlParameter("@AdditionalInformation", SqlDbType.Xml) { Value = additionalInformation });

            var result = await command.ExecuteScalarAsync(cancellationToken);

            return result is not null && result is not DBNull && Convert.ToInt32(result) > 0;
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Database error executing {Procedure} for region {RegionId} and commune {CommuneId}.", UpdateProcedure, regionId, communeId);
            throw new DataAccessException(UpdateProcedure, ex);
        }
    }

    private static Commune MapCommune(
        SqlDataReader reader,
        int communeIdOrdinal,
        int regionIdOrdinal,
        int nameOrdinal,
        int additionalInformationOrdinal)
    {
        return new Commune
        {
            CommuneId = reader.GetInt32(communeIdOrdinal),
            RegionId = reader.GetInt32(regionIdOrdinal),
            Name = reader.IsDBNull(nameOrdinal) ? string.Empty : reader.GetString(nameOrdinal),
            AdditionalInformation = reader.IsDBNull(additionalInformationOrdinal) ? null : reader.GetString(additionalInformationOrdinal)
        };
    }
}