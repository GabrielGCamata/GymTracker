using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Model;

namespace GymTracker.Application.Commands.Exercises;

public sealed class CreateExerciseCommandHandler(IExerciseWriteRepository repository) : ICommandHandler<CreateExerciseCommand, int>
{
	public async Task<int> HandleAsync(CreateExerciseCommand command, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(command.Name))
			throw new ArgumentException("Exercise name is required.", nameof(command));

		var exercise = new Exercise(command.Name.Trim(), command.MuscleGroup);

		// var existingExercise = await repository.GetByNameAsync(exercise.Name, cancellationToken);
		// if (existingExercise is not null)
		// 	throw new InvalidOperationException($"An exercise with the name '{exercise.Name}' already exists.");

		repository.Add(exercise);
		await repository.SaveChangesAsync(cancellationToken);

		return exercise.Id;
	}
}
