using System.ComponentModel;

namespace GymTracker.Enums;

public enum MuscleGroup
{
	[Description("Peito")]
	Chest = 1,
	[Description("Costas")]
	Back = 2,
	[Description("Ombros")]
	Shoulders = 3,
	[Description("Braços")]
	Arms = 4,
	[Description("Pernas")]
	Legs = 5,
	[Description("Abdômen")]
	Core = 6
}
