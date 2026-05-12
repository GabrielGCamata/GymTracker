using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed class GetWorkoutStatsQueryHandler(IWorkoutLogReadRepository repository)
	: IQueryHandler<GetWorkoutStatsQuery, WorkoutStatsDto>
{
	public async Task<WorkoutStatsDto> HandleAsync(GetWorkoutStatsQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetStatsAsync(query.StartDate, query.EndDate, cancellationToken);
	}
}
