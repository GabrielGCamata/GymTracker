namespace GymTracker.Dtos;

public sealed class CreateWorkoutLogDto
{
	public int ExerciseId { get; set; }
	public DateTime Date { get; set; }
	public string? Notes { get; set; }
	public List<WorkoutSetDto> Sets { get; set; } = new();
}
