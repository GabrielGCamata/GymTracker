using GymTracker.Enums;

namespace GymTracker.Data.Repositories;

internal sealed class WorkoutLogReadRow
{
	public int Id { get; init; }
	public int ExerciseId { get; init; }
	public string ExerciseName { get; init; } = string.Empty;
	public MuscleGroup MuscleGroup { get; init; }
	public DateTime Date { get; init; }
	public string? Notes { get; init; }
	public int? SetId { get; init; }
	public int? SetNumber { get; init; }
	public float? Load { get; init; }
	public int? Reps { get; init; }
	public SetType? Type { get; init; }
}
