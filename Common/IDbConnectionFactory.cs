using System.Data;
using Microsoft.Data.SqlClient;

namespace POS.Api.Common;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PosDb")
            ?? throw new InvalidOperationException("Connection string 'PosDb' not found.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
