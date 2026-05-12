using Dapper;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;
using GymTracker.Enums;

namespace GymTracker.Data.Repositories;

public sealed class WorkoutLogReadRepository(IDbConnectionFactory connectionFactory) : IWorkoutLogReadRepository
{
	public async Task<IEnumerable<WorkoutLogDto>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var sql = $"{WorkoutLogSql.Select} {WorkoutLogSql.Order}";
		var rows = await QueryWorkoutLogRowsAsync(sql, cancellationToken: cancellationToken);

		return WorkoutLogReadModelMapper.Map(rows);
	}

	public async Task<WorkoutLogDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		var sql = $"""
			{WorkoutLogSql.Select}
			WHERE w."Id" = @Id
			{WorkoutLogSql.Order}
			""";

		var rows = await QueryWorkoutLogRowsAsync(sql, new { Id = id }, cancellationToken);
		return WorkoutLogReadModelMapper.Map(rows).FirstOrDefault();
	}

	public async Task<IEnumerable<WorkoutLogDto>> GetByExerciseAsync(int exerciseId, CancellationToken cancellationToken = default)
	{
		var sql = $"""
			{WorkoutLogSql.Select}
			WHERE w."ExerciseId" = @ExerciseId
			{WorkoutLogSql.Order}
			""";

		var rows = await QueryWorkoutLogRowsAsync(sql, new { ExerciseId = exerciseId }, cancellationToken);
		return WorkoutLogReadModelMapper.Map(rows);
	}

	public async Task<IEnumerable<WorkoutLogDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
	{
		var sql = $"""
			{WorkoutLogSql.Select}
			WHERE w."Date" >= @StartDate AND w."Date" <= @EndDate
			{WorkoutLogSql.Order}
			""";

		var rows = await QueryWorkoutLogRowsAsync(sql, new { StartDate = startDate, EndDate = endDate }, cancellationToken);
		return WorkoutLogReadModelMapper.Map(rows);
	}

	public async Task<WorkoutStatsDto> GetStatsAsync(DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default)
	{
		const string sql = """
			SELECT
				COUNT(DISTINCT w."ExerciseId")::int AS "TotalExercises",
				COUNT(s."Id") FILTER (WHERE s."Type" = @Working)::int AS "WorkingSets",
				COUNT(s."Id") FILTER (WHERE s."Type" = @Feeder)::int AS "FeederSets",
				COUNT(s."Id") FILTER (WHERE s."Type" = @WarmUp)::int AS "WarmUpSets",
				COALESCE(SUM(s."Load" * s."Reps") FILTER (WHERE s."Type" = @Working), 0)::real AS "TotalVolume",
				COALESCE(AVG(s."Load") FILTER (WHERE s."Type" = @Working), 0)::real AS "AverageLoad"
			FROM "WorkoutLogs" w
			LEFT JOIN "WorkoutSets" s ON s."WorkoutLogId" = w."Id"
			WHERE (@StartDate IS NULL OR w."Date" >= @StartDate)
			  AND (@EndDate IS NULL OR w."Date" <= @EndDate);
			""";

		var parameters = new
		{
			StartDate = startDate,
			EndDate = endDate,
			Working = (int)SetType.Working,
			Feeder = (int)SetType.Feeder,
			WarmUp = (int)SetType.WarmUp
		};

		await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
		return await connection.QuerySingleAsync<WorkoutStatsDto>(
			new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
	}

	public async Task<IEnumerable<ExerciseProgressDto>> GetProgressAsync(CancellationToken cancellationToken = default)
	{
		const string sql = """
			SELECT
				e."Id" AS "ExerciseId",
				e."Name" AS "ExerciseName",
				e."MuscleGroup",
				w."Id" AS "WorkoutLogId",
				w."Date",
				s."Load"
			FROM "Exercises" e
			JOIN "WorkoutLogs" w ON w."ExerciseId" = e."Id"
			JOIN "WorkoutSets" s ON s."WorkoutLogId" = w."Id"
			WHERE s."Type" = @Working
			ORDER BY e."Name", w."Date" DESC, w."Id" DESC;
			""";

		await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
		var rows = await connection.QueryAsync<ExerciseProgressReadRow>(
			new CommandDefinition(sql, new { Working = (int)SetType.Working }, cancellationToken: cancellationToken));

		return rows
			.GroupBy(r => new { r.ExerciseId, r.ExerciseName, r.MuscleGroup })
			.Select(group =>
			{
				var logs = group
					.GroupBy(r => new { r.WorkoutLogId, r.Date })
					.OrderByDescending(log => log.Key.Date)
					.ThenByDescending(log => log.Key.WorkoutLogId)
					.ToList();

				var currentMaxLoad = logs.First().Max(r => r.Load);
				var previousMaxLoad = logs.Skip(1).SelectMany(log => log).Select(r => r.Load).DefaultIfEmpty(0).Max();

				return new ExerciseProgressDto
				{
					ExerciseId = group.Key.ExerciseId,
					ExerciseName = group.Key.ExerciseName,
					MuscleGroup = group.Key.MuscleGroup,
					CurrentMaxLoad = currentMaxLoad,
					PreviousMaxLoad = previousMaxLoad,
					LoadProgress = currentMaxLoad - previousMaxLoad,
					TotalValidSets = group.Count()
				};
			})
			.OrderByDescending(progress => progress.LoadProgress)
			.ToList();
	}

	private async Task<IEnumerable<WorkoutLogReadRow>> QueryWorkoutLogRowsAsync(
		string sql,
		object? parameters = null,
		CancellationToken cancellationToken = default)
	{
		await using var connection = await connectionFactory.CreateOpenConnectionAsync(cancellationToken);
		return await connection.QueryAsync<WorkoutLogReadRow>(
			new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
	}

	private sealed class ExerciseProgressReadRow
	{
		public int ExerciseId { get; init; }
		public string ExerciseName { get; init; } = string.Empty;
		public MuscleGroup MuscleGroup { get; init; }
		public int WorkoutLogId { get; init; }
		public DateTime Date { get; init; }
		public float Load { get; init; }
	}
}
