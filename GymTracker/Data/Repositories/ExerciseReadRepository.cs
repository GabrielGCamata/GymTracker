using Dapper;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Data.Repositories;

public sealed class ExerciseReadRepository(IDbConnectionFactory connectionFactory) : IExerciseReadRepository
{
	public async Task<IEnumerable<ExerciseDto>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		const string sql = """
			SELECT "Id", "Name", "MuscleGroup"
			FROM "Exercises"
			ORDER BY "Name";
			""";

		await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
		return await connection.QueryAsync<ExerciseDto>(new CommandDefinition(sql, cancellationToken: cancellationToken));
	}

	public async Task<ExerciseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		const string sql = """
			SELECT "Id", "Name", "MuscleGroup"
			FROM "Exercises"
			WHERE "Id" = @Id;
			""";

		await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
		return await connection.QuerySingleOrDefaultAsync<ExerciseDto>(
			new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
	}
}
