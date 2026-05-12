using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;

namespace GymTracker.Application.Queries.Exercises;

public sealed class GetExerciseByIdQueryHandler(IExerciseReadRepository repository)
	: IQueryHandler<GetExerciseByIdQuery, ExerciseDto?>
{
	public async Task<ExerciseDto?> HandleAsync(GetExerciseByIdQuery query, CancellationToken cancellationToken = default)
	{
		return await repository.GetByIdAsync(query.Id, cancellationToken);
	}
}
