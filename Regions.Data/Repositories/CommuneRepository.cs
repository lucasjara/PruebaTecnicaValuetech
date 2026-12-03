using System.Data;
using Microsoft.Data.SqlClient;
using Regions.Data.Database;
using Regions.Data.Interfaces;
using Regions.Data.Models;

namespace Regions.Data.Repositories;

public sealed class CommuneRepository : ICommuneRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public CommuneRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<Commune>> GetByRegionIdAsync(int regionId)
    {
        var communes = new List<Commune>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand("usp_Commune_GetByRegionId", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@RegionId", regionId));

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            communes.Add(MapCommune(reader));
        }

        return communes;
    }

    public async Task<Commune?> GetByIdAsync(int regionId, int communeId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand("usp_Commune_GetById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@RegionId", regionId));
        command.Parameters.Add(new SqlParameter("@CommuneId", communeId));

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapCommune(reader);
        }

        return null;
    }

    public async Task<bool> UpdateAdditionalInformationAsync(int regionId, int communeId, string additionalInformation)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand("usp_Commune_UpdateAdditionalInformation", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@RegionId", regionId));
        command.Parameters.Add(new SqlParameter("@CommuneId", communeId));
        command.Parameters.Add(new SqlParameter("@AdditionalInformation", additionalInformation));

        var result = await command.ExecuteScalarAsync();

        return result is not null && result is not DBNull && Convert.ToInt32(result) > 0;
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