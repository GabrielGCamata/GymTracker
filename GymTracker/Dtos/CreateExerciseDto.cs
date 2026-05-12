using System.ComponentModel.DataAnnotations;
using GymTracker.Enums;

namespace GymTracker.Dtos;

public sealed class CreateExerciseDto
{
	[Required]
	[MaxLength(100)]
	public string Name { get; set; } = string.Empty;

	public MuscleGroup MuscleGroup { get; set; }
}
