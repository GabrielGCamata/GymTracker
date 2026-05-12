using GymTracker.Model;

namespace GymTracker.Application.Abstractions.Repositories;

public interface IExerciseWriteRepository
{
	Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
	Task<Exercise?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
	void Add(Exercise exercise);
	void Remove(Exercise exercise);
	Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
