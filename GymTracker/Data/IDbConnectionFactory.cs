using System.Data.Common;

namespace GymTracker.Data;

public interface IDbConnectionFactory
{
	ValueTask<DbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
