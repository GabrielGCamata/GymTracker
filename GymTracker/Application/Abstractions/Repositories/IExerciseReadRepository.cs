using GymTracker.Dtos;

namespace GymTracker.Application.Abstractions.Repositories;

public interface IExerciseReadRepository
{
	Task<IEnumerable<ExerciseDto>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<ExerciseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
