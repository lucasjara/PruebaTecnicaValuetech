using System.Data;
using Microsoft.Data.SqlClient;
using Regions.Data.Database;
using Regions.Data.Interfaces;
using Regions.Data.Models;

namespace Regions.Data.Repositories;

public sealed class RegionRepository : IRegionRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public RegionRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<Region>> GetAllAsync()
    {
        var regions = new List<Region>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand("usp_Region_GetAll", connection)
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

    public async Task<Region?> GetByIdAsync(int regionId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand("usp_Region_GetById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@RegionId", regionId));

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
}