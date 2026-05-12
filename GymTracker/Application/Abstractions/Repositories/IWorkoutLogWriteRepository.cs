using GymTracker.Model;

namespace GymTracker.Application.Abstractions.Repositories;

public interface IWorkoutLogWriteRepository
{
	Task<WorkoutLog?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
	void Add(WorkoutLog workoutLog);
	void Remove(WorkoutLog workoutLog);
	Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
