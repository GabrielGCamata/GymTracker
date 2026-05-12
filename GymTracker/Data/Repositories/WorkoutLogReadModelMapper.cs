using GymTracker.Dtos;

namespace GymTracker.Data.Repositories;

internal static class WorkoutLogReadModelMapper
{
	public static List<WorkoutLogDto> Map(IEnumerable<WorkoutLogReadRow> rows)
	{
		var logs = new Dictionary<int, WorkoutLogDto>();

		foreach (var row in rows)
		{
			if (!logs.TryGetValue(row.Id, out var log))
			{
				log = new WorkoutLogDto
				{
					Id = row.Id,
					ExerciseId = row.ExerciseId,
					ExerciseName = row.ExerciseName,
					MuscleGroup = row.MuscleGroup,
					Date = row.Date,
					Notes = row.Notes,
					Sets = []
				};

				logs.Add(row.Id, log);
			}

			if (row.SetId.HasValue)
			{
				log.Sets.Add(new WorkoutSetDto
				{
					Id = row.SetId.Value,
					SetNumber = row.SetNumber ?? 0,
					Load = row.Load ?? 0,
					Reps = row.Reps ?? 0,
					Type = row.Type!.Value
				});
			}
		}

		return logs.Values.ToList();
	}
}
