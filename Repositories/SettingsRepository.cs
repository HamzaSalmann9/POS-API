using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface ISettingsRepository
{
    Task<IEnumerable<Setting>> GetAllAsync();
    Task SetAsync(string key, string value);
}

public class SettingsRepository : ISettingsRepository
{
    private readonly IDbConnectionFactory _factory;
    public SettingsRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<IEnumerable<Setting>> GetAllAsync()
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<Setting>(
            "sp_Settings_GetAll", commandType: CommandType.StoredProcedure);
    }

    public async Task SetAsync(string key, string value)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_Settings_Set", new { Key = key, Value = value },
            commandType: CommandType.StoredProcedure);
    }
}
