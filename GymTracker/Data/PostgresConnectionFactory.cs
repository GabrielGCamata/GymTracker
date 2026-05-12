using System.Data.Common;
using Npgsql;

namespace GymTracker.Data;

public sealed class PostgresConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
	public async ValueTask<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection")
			?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not configured.");

		var connection = new NpgsqlConnection(connectionString);
		await connection.OpenAsync(cancellationToken);

		return connection;
	}
}
