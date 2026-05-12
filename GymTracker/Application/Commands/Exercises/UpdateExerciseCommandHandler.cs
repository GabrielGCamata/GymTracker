using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;

namespace GymTracker.Application.Commands.Exercises;

public sealed class UpdateExerciseCommandHandler(IExerciseWriteRepository repository) : ICommandHandler<UpdateExerciseCommand, bool>
{
	public async Task<bool> HandleAsync(UpdateExerciseCommand command, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(command.Name))
			throw new ArgumentException("Exercise name is required.", nameof(command));

		var exercise = await repository.GetByIdAsync(command.Id, cancellationToken);
		if (exercise is null)
			return false;

		exercise.SetName(command.Name.Trim());
		exercise.SetMuscleGroup(command.MuscleGroup);

		await repository.SaveChangesAsync(cancellationToken);
		return true;
	}
}
