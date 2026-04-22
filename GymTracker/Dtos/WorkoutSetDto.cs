using GymTracker.Enums;

namespace GymTracker.Dtos;

public sealed class WorkoutSetDto
{
	public int Id { get; set; }
	public int SetNumber { get; set; }
	public float Load { get; set; }
	public int Reps { get; set; }
	public SetType Type { get; set; }
}
