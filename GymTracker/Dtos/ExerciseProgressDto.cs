using GymTracker.Enums;

namespace GymTracker.Dtos;

public sealed class ExerciseProgressDto
{
	public int ExerciseId { get; set; }
	public string ExerciseName { get; set; } = string.Empty;
	public MuscleGroup MuscleGroup { get; set; }
	public float CurrentMaxLoad { get; set; }
	public float PreviousMaxLoad { get; set; }
	public float LoadProgress { get; set; }
	public int TotalValidSets { get; set; }
}