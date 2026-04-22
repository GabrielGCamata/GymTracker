using GymTracker.Dtos;

namespace GymTracker.Interfaces.Services;

public interface IExerciseService
{
	Task<IEnumerable<ExerciseDto>> GetAllExercisesAsync();
	Task<ExerciseDto?> GetExerciseByIdAsync(int id);
	Task<ExerciseDto> CreateExerciseAsync(ExerciseDto exerciseDto);
	Task<ExerciseDto?> UpdateExerciseAsync(int id, ExerciseDto exerciseDto);
	Task<bool> DeleteExerciseAsync(int id);
}
