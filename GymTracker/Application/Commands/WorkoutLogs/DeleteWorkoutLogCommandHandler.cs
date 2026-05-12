using GymTracker.Application.Abstractions;
using GymTracker.Application.Abstractions.Repositories;

namespace GymTracker.Application.Commands.WorkoutLogs;

public sealed class DeleteWorkoutLogCommandHandler(IWorkoutLogWriteRepository repository) : ICommandHandler<DeleteWorkoutLogCommand, bool>
{
	public async Task<bool> HandleAsync(DeleteWorkoutLogCommand command, CancellationToken cancellationToken = default)
	{
		var workoutLog = await repository.GetByIdAsync(command.Id, cancellationToken);
		if (workoutLog is null)
			return false;

		repository.Remove(workoutLog);
		await repository.SaveChangesAsync(cancellationToken);

		return true;
	}
}
