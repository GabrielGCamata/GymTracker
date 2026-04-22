using GymTracker.Data;
using GymTracker.Dtos;
using GymTracker.Interfaces.Services;
using GymTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Services;

public class ExerciseService(AppDbContext context) : IExerciseService
{
	public async Task<IEnumerable<ExerciseDto>> GetAllExercisesAsync()
	{
		return await context.Exercises
			.Select(e => new ExerciseDto
			{
				Id = e.Id,
				Name = e.Name,
				MuscleGroup = e.MuscleGroup
			})
			.OrderBy(e => e.Name)
			.ToListAsync();
	}

	public async Task<ExerciseDto?> GetExerciseByIdAsync(int id)
	{
		var exercise = await context.Exercises.FindAsync(id);
		if (exercise == null) return null;

		return new ExerciseDto
		{
			Id = exercise.Id,
			Name = exercise.Name,
			MuscleGroup = exercise.MuscleGroup
		};
	}

	public async Task<ExerciseDto> CreateExerciseAsync(ExerciseDto exerciseDto)
	{
		var exercise = new Exercise(exerciseDto.Name, exerciseDto.MuscleGroup);

		context.Exercises.Add(exercise);
		await context.SaveChangesAsync();

		exerciseDto.Id = exercise.Id;
		return exerciseDto;
	}

	public async Task<ExerciseDto?> UpdateExerciseAsync(int id, ExerciseDto exerciseDto)
	{
		var exercise = await context.Exercises.FindAsync(id);
		if (exercise == null) return null;

		exercise.SetName(exerciseDto.Name);
		exercise.SetMuscleGroup(exerciseDto.MuscleGroup);

		await context.SaveChangesAsync();

		exerciseDto.Id = exercise.Id;
		return exerciseDto;
	}

	public async Task<bool> DeleteExerciseAsync(int id)
	{
		var exercise = await context.Exercises.FindAsync(id);
		if (exercise == null) return false;

		context.Exercises.Remove(exercise);
		await context.SaveChangesAsync();
		return true;
	}
}