using GymTracker.Dtos;

namespace GymTracker.Application.Abstractions.Repositories;

public interface IWorkoutLogReadRepository
{
	Task<IEnumerable<WorkoutLogDto>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<WorkoutLogDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
	Task<IEnumerable<WorkoutLogDto>> GetByExerciseAsync(int exerciseId, CancellationToken cancellationToken = default);
	Task<IEnumerable<WorkoutLogDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
	Task<WorkoutStatsDto> GetStatsAsync(DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken = default);
	Task<IEnumerable<ExerciseProgressDto>> GetProgressAsync(CancellationToken cancellationToken = default);
}
