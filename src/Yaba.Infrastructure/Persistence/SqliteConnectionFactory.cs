using System.Data;
using Microsoft.Data.Sqlite;

namespace Yaba.Infrastructure.Persistence;

public sealed class SqliteConnectionFactory(string connectionString) : IDbConnectionFactory
{
    private readonly string _connectionString = connectionString;

    public IDbConnection Create() => new SqliteConnection(_connectionString);
}
