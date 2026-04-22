using GymTracker.Data;
using GymTracker.Dtos;
using GymTracker.Enums;
using GymTracker.Interfaces.Services;
using GymTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Services;

public class WorkoutLogService(AppDbContext context) : IWorkoutLogService
{
	public async Task<IEnumerable<WorkoutLogDto>> GetAllWorkoutLogsAsync()
	{
		return await context.WorkoutLogs
			.Include(w => w.Exercise)
			.Include(w => w.Sets)
			.OrderByDescending(w => w.Date)
			.Select(w => MapToDto(w))
			.ToListAsync();
	}

	public async Task<WorkoutLogDto?> GetWorkoutLogByIdAsync(int id)
	{
		var workoutLog = await context.WorkoutLogs
			.Include(w => w.Exercise)
			.Include(w => w.Sets)
			.FirstOrDefaultAsync(w => w.Id == id);

		return workoutLog == null ? null : MapToDto(workoutLog);
	}

	public async Task<IEnumerable<WorkoutLogDto>> GetWorkoutLogsByExerciseAsync(int exerciseId)
	{
		return await context.WorkoutLogs
			.Include(w => w.Exercise)
			.Include(w => w.Sets)
			.Where(w => w.ExerciseId == exerciseId)
			.OrderByDescending(w => w.Date)
			.Select(w => MapToDto(w))
			.ToListAsync();
	}

	public async Task<IEnumerable<WorkoutLogDto>> GetWorkoutLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
	{
		return await context.WorkoutLogs
			.Include(w => w.Exercise)
			.Include(w => w.Sets)
			.Where(w => w.Date >= startDate && w.Date <= endDate)
			.OrderByDescending(w => w.Date)
			.Select(w => MapToDto(w))
			.ToListAsync();
	}

	public async Task<WorkoutLogDto> CreateWorkoutLogAsync(CreateWorkoutLogDto workoutLogDto)
	{
		var workoutLog = new WorkoutLog(workoutLogDto.ExerciseId, workoutLogDto.Date, workoutLogDto.Notes);

		foreach (var setDto in workoutLogDto.Sets)
		{
			var workoutSet = new WorkoutSet(
				workoutLog.Id,
				setDto.SetNumber,
				setDto.Load,
				setDto.Reps,
				setDto.Type
			);

			workoutLog.Sets.Add(workoutSet);
		}

		context.WorkoutLogs.Add(workoutLog);
		await context.SaveChangesAsync();

		return await GetWorkoutLogByIdAsync(workoutLog.Id) ?? throw new Exception("Failed to retrieve created workout log");
	}

	public async Task<bool> DeleteWorkoutLogAsync(int id)
	{
		var workoutLog = await context.WorkoutLogs.FindAsync(id);
		if (workoutLog == null) return false;

		context.WorkoutLogs.Remove(workoutLog);
		await context.SaveChangesAsync();
		return true;
	}

	public async Task<WorkoutStatsDto> GetWorkoutStatsAsync(DateTime? startDate = null, DateTime? endDate = null)
	{
		var query = context.WorkoutLogs
			.Include(w => w.Sets)
			.Include(w => w.Exercise)
			.AsQueryable();

		if (startDate.HasValue)
			query = query.Where(w => w.Date >= startDate.Value);

		if (endDate.HasValue)
			query = query.Where(w => w.Date <= endDate.Value);

		var logs = await query.ToListAsync();
		var allSets = logs.SelectMany(w => w.Sets).ToList();

		var validSets = allSets.Where(s => s.Type == SetType.Working).ToList();
		var totalVolume = validSets.Sum(s => s.Load * s.Reps);
		var avgLoad = validSets.Any() ? validSets.Average(s => s.Load) : 0;

		return new WorkoutStatsDto
		{
			TotalExercises = logs.Select(w => w.ExerciseId).Distinct().Count(),
			WorkingSets = allSets.Count(s => s.Type == SetType.Working),
			FedeerSets = allSets.Count(s => s.Type == SetType.Feeder),
			WarmUpSets = allSets.Count(s => s.Type == SetType.WarmUp),
			TotalVolume = totalVolume,
			AverageLoad = avgLoad
		};
	}

	public async Task<IEnumerable<ExerciseProgressDto>> GetExerciseProgressAsync()
	{
		var exercises = await context.Exercises
			.Include(e => e.WorkoutLogs)
			.ThenInclude(w => w.Sets)
			.ToListAsync();

		var progressList = new List<ExerciseProgressDto>();

		foreach (var exercise in exercises)
		{
			var logs = exercise.WorkoutLogs.OrderByDescending(w => w.Date).ToList();
			if (!logs.Any()) continue;

			var validSets = logs.SelectMany(w => w.Sets)
				.Where(s => s.Type == SetType.Working)
				.ToList();

			if (!validSets.Any()) continue;

			var latestLog = logs.First();
			var latestMaxLoad = latestLog.Sets
				.Where(s => s.Type == SetType.Working)
				.Max(s => s.Load);

			var previousLogs = logs.Skip(1).ToList();
			var previousMaxLoad = 0f;

			if (previousLogs.Any())
			{
				var previousValidSets = previousLogs
					.SelectMany(w => w.Sets)
					.Where(s => s.Type == SetType.Working)
					.ToList();

				if (previousValidSets.Any())
					previousMaxLoad = previousValidSets.Max(s => s.Load);
			}

			progressList.Add(new ExerciseProgressDto
			{
				ExerciseId = exercise.Id,
				ExerciseName = exercise.Name,
				MuscleGroup = exercise.MuscleGroup,
				CurrentMaxLoad = latestMaxLoad,
				PreviousMaxLoad = previousMaxLoad,
				LoadProgress = latestMaxLoad - previousMaxLoad,
				TotalValidSets = validSets.Count
			});
		}

		return progressList.OrderByDescending(p => p.LoadProgress);
	}

	private static WorkoutLogDto MapToDto(WorkoutLog workoutLog)
	{
		return new WorkoutLogDto
		{
			Id = workoutLog.Id,
			ExerciseId = workoutLog.ExerciseId,
			ExerciseName = workoutLog.Exercise.Name,
			MuscleGroup = workoutLog.Exercise.MuscleGroup,
			Date = workoutLog.Date,
			Notes = workoutLog.Notes,
			Sets = workoutLog.Sets.Select(s => new WorkoutSetDto
			{
				Id = s.Id,
				SetNumber = s.SetNumber,
				Load = s.Load,
				Reps = s.Reps,
				Type = s.Type
			}).ToList()
		};
	}
}