using GymTracker.Enums;

namespace GymTracker.Dtos;

public sealed class WorkoutLogDto
{
	public int Id { get; set; }
	public int ExerciseId { get; set; }
	public string? ExerciseName { get; set; }
	public MuscleGroup? MuscleGroup { get; set; }
	public DateTime Date { get; set; }
	public string? Notes { get; set; } = string.Empty;
	public List<WorkoutSetDto> Sets { get; set; } = new();
}