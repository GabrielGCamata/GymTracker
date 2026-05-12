using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed class GetWorkoutLogsByDateRangeQueryHandler(IWorkoutLogReadRepository repository)
	: IQueryHandler<GetWorkoutLogsByDateRangeQuery, IEnumerable<WorkoutLogDto>>
{
	public async Task<IEnumerable<WorkoutLogDto>> HandleAsync(GetWorkoutLogsByDateRangeQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetByDateRangeAsync(query.StartDate, query.EndDate, cancellationToken);
	}
}
