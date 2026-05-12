using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Data.Repositories;

public sealed class ExerciseWriteRepository(AppDbContext context) : IExerciseWriteRepository
{
	public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
	{
		return context.Exercises.AnyAsync(exercise => exercise.Id == id, cancellationToken);
	}

	public async Task<Exercise?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
	{
		return await context.Exercises.FindAsync([id], cancellationToken);
	}

	public void Add(Exercise exercise)
	{
		context.Exercises.Add(exercise);
	}

	public void Remove(Exercise exercise)
	{
		context.Exercises.Remove(exercise);
	}

	public Task SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		return context.SaveChangesAsync(cancellationToken);
	}
}
