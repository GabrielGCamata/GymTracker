using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.Exercises;

public sealed class GetAllExercisesQueryHandler(IExerciseReadRepository repository)
	: IQueryHandler<GetAllExercisesQuery, IEnumerable<ExerciseDto>>
{
	public async Task<IEnumerable<ExerciseDto>> HandleAsync(GetAllExercisesQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetAllAsync(cancellationToken);
	}
}
