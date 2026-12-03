using System.Data;
using Microsoft.Data.SqlClient;
using Regions.Data.Database;
using Regions.Data.Exceptions;
using Regions.Data.Interfaces;
using Regions.Data.Models;

namespace Regions.Data.Repositories;

public sealed class CommuneRepository : ICommuneRepository
{
    private const string GetByRegionIdProcedure = "usp_Commune_GetByRegionId";
    private const string GetByIdProcedure = "usp_Commune_GetById";
    private const string UpdateProcedure = "usp_Commune_UpdateAdditionalInformation";

    private readonly SqlConnectionFactory _connectionFactory;

    public CommuneRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<Commune>> GetByRegionIdAsync(int regionId)
    {
        try
        {
            var communes = new List<Commune>();

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new SqlCommand(GetByRegionIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                communes.Add(MapCommune(reader));
            }

            return communes;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(GetByRegionIdProcedure, ex);
        }
    }

    public async Task<Commune?> GetByIdAsync(int regionId, int communeId)
    {
        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new SqlCommand(GetByIdProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });
            command.Parameters.Add(new SqlParameter("@CommuneId", SqlDbType.Int) { Value = communeId });

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapCommune(reader);
            }

            return null;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(GetByIdProcedure, ex);
        }
    }

    public async Task<bool> UpdateAdditionalInformationAsync(int regionId, int communeId, string additionalInformation)
    {
        try
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new SqlCommand(UpdateProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@RegionId", SqlDbType.Int) { Value = regionId });
            command.Parameters.Add(new SqlParameter("@CommuneId", SqlDbType.Int) { Value = communeId });
            command.Parameters.Add(new SqlParameter("@AdditionalInformation", SqlDbType.Xml) { Value = additionalInformation });

            var result = await command.ExecuteScalarAsync();

            return result is not null && result is not DBNull && Convert.ToInt32(result) > 0;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(UpdateProcedure, ex);
        }
    }

    private static Commune MapCommune(SqlDataReader reader)
    {
        return new Commune
        {
            CommuneId = reader.GetInt32(0),
            RegionId = reader.GetInt32(1),
            Name = reader.GetString(2),
            AdditionalInformation = reader.IsDBNull(3) ? null : reader.GetString(3)
        };
    }
}