using Npgsql;
using System.Data;

namespace escuchadorQrTarjetas.Services.Persistence;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(connectionString);
        _connectionString = connectionString;
    }

    public IDbConnection Crear() => new NpgsqlConnection(_connectionString);
}
