using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed class GetAllWorkoutLogsQueryHandler(IWorkoutLogReadRepository repository)
	: IQueryHandler<GetAllWorkoutLogsQuery, IEnumerable<WorkoutLogDto>>
{
	public async Task<IEnumerable<WorkoutLogDto>> HandleAsync(GetAllWorkoutLogsQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetAllAsync(cancellationToken);
	}
}
