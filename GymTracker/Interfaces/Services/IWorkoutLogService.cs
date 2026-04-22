using GymTracker.Dtos;

namespace GymTracker.Interfaces.Services;

public interface IWorkoutLogService
{
	Task<IEnumerable<WorkoutLogDto>> GetAllWorkoutLogsAsync();
	Task<WorkoutLogDto?> GetWorkoutLogByIdAsync(int id);
	Task<IEnumerable<WorkoutLogDto>> GetWorkoutLogsByExerciseAsync(int exerciseId);
	Task<IEnumerable<WorkoutLogDto>> GetWorkoutLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
	Task<WorkoutLogDto> CreateWorkoutLogAsync(CreateWorkoutLogDto workoutLogDto);
	Task<bool> DeleteWorkoutLogAsync(int id);
	Task<WorkoutStatsDto> GetWorkoutStatsAsync(DateTime? startDate = null, DateTime? endDate = null);
	Task<IEnumerable<ExerciseProgressDto>> GetExerciseProgressAsync();
}