using System.Data;
using Dapper;
using POS.Api.Common;
using POS.Api.Models;

namespace POS.Api.Repositories;

public interface IUserRepository
{
    Task<int> CreateAsync(string username, string passwordHash, string role);
    Task<User?> GetByUsernameAsync(string username);
    Task<IEnumerable<User>> GetAllAsync();
    Task SetActiveAsync(int id, bool isActive);
}

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;
    public UserRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> CreateAsync(string username, string passwordHash, string role)
    {
        using var conn = _factory.CreateConnection();
        var p = new DynamicParameters();
        p.Add("Username", username);
        p.Add("PasswordHash", passwordHash);
        p.Add("Role", role);
        return await conn.ExecuteScalarAsync<int>(
            "sp_User_Create", p, commandType: CommandType.StoredProcedure);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "sp_User_GetByUsername", new { Username = username },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using var conn = _factory.CreateConnection();
        return await conn.QueryAsync<User>(
            "sp_User_GetAll", commandType: CommandType.StoredProcedure);
    }

    public async Task SetActiveAsync(int id, bool isActive)
    {
        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(
            "sp_User_SetActive", new { Id = id, IsActive = isActive },
            commandType: CommandType.StoredProcedure);
    }
}
