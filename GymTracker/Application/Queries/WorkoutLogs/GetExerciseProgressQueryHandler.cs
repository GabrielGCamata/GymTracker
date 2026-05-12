using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed class GetExerciseProgressQueryHandler(IWorkoutLogReadRepository repository)
	: IQueryHandler<GetExerciseProgressQuery, IEnumerable<ExerciseProgressDto>>
{
	public async Task<IEnumerable<ExerciseProgressDto>> HandleAsync(GetExerciseProgressQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetProgressAsync(cancellationToken);
	}
}
