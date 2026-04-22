using GymTracker.Enums;

namespace GymTracker.Dtos;

public sealed class ExerciseDto
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public MuscleGroup MuscleGroup { get; set; }
}