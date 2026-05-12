using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed class GetWorkoutLogByIdQueryHandler(IWorkoutLogReadRepository repository)
	: IQueryHandler<GetWorkoutLogByIdQuery, WorkoutLogDto?>
{
	public async Task<WorkoutLogDto?> HandleAsync(GetWorkoutLogByIdQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetByIdAsync(query.Id, cancellationToken);
	}
}
