using GymTracker.Enums;

namespace GymTracker.Application.Commands.WorkoutLogs;

public sealed record CreateWorkoutLogCommand(
	int ExerciseId,
	DateTime Date,
	string? Notes,
	IReadOnlyCollection<CreateWorkoutSetCommandItem> Sets);

public sealed record CreateWorkoutSetCommandItem(
	int SetNumber,
	float Load,
	int Reps,
	SetType Type);
