using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Model;

namespace GymTracker.Application.Commands.WorkoutLogs;

public sealed class CreateWorkoutLogCommandHandler(
	IExerciseWriteRepository exerciseRepository,
	IWorkoutLogWriteRepository workoutLogRepository) : ICommandHandler<CreateWorkoutLogCommand, int>
{
	public async Task<int> HandleAsync(CreateWorkoutLogCommand command, CancellationToken cancellationToken = default)
	{
		var exerciseExists = await exerciseRepository.ExistsAsync(command.ExerciseId, cancellationToken);
		if (!exerciseExists)
			throw new KeyNotFoundException($"Exercise {command.ExerciseId} was not found.");

		if (command.Sets.Count == 0)
			throw new ArgumentException("At least one workout set is required.", nameof(command));

		var workoutLog = new WorkoutLog(command.ExerciseId, command.Date, command.Notes);

		foreach (var set in command.Sets.OrderBy(s => s.SetNumber))
		{
			if (set.SetNumber <= 0)
				throw new ArgumentException("Set number must be greater than zero.", nameof(command));

			if (set.Load < 0)
				throw new ArgumentException("Load cannot be negative.", nameof(command));

			if (set.Reps <= 0)
				throw new ArgumentException("Reps must be greater than zero.", nameof(command));

			workoutLog.Sets.Add(new WorkoutSet(set.SetNumber, set.Load, set.Reps, set.Type));
		}

		workoutLogRepository.Add(workoutLog);
		await workoutLogRepository.SaveChangesAsync(cancellationToken);

		return workoutLog.Id;
	}
}
