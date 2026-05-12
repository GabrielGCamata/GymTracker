using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed class GetWorkoutLogsByExerciseQueryHandler(IWorkoutLogReadRepository repository)
	: IQueryHandler<GetWorkoutLogsByExerciseQuery, IEnumerable<WorkoutLogDto>>
{
	public async Task<IEnumerable<WorkoutLogDto>> HandleAsync(GetWorkoutLogsByExerciseQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetByExerciseAsync(query.ExerciseId, cancellationToken);
	}
}
