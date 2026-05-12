using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Model;

namespace GymTracker.Data.Repositories;

public sealed class WorkoutLogWriteRepository(AppDbContext context) : IWorkoutLogWriteRepository
{
	public async Task<WorkoutLog?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.WorkoutLogs.FindAsync([id], cancellationToken);
	}

	public void Add(WorkoutLog workoutLog)
	{
		context.WorkoutLogs.Add(workoutLog);
	}

	public void Remove(WorkoutLog workoutLog)
	{
		context.WorkoutLogs.Remove(workoutLog);
	}

	public Task SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		return context.SaveChangesAsync(cancellationToken);
	}
}
