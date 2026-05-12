using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;

namespace GymTracker.Application.Commands.Exercises;

public sealed class DeleteExerciseCommandHandler(IExerciseWriteRepository repository) : ICommandHandler<DeleteExerciseCommand, bool>
{
	public async Task<bool> HandleAsync(DeleteExerciseCommand command, CancellationToken cancellationToken = default)
	{
		var exercise = await repository.GetByIdAsync(command.Id, cancellationToken);
		if (exercise is null)
			return false;

		repository.Remove(exercise);
		await repository.SaveChangesAsync(cancellationToken);

		return true;
	}
}
