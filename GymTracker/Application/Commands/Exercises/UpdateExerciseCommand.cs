using GymTracker.Enums;

namespace GymTracker.Application.Commands.Exercises;

public sealed record UpdateExerciseCommand(int Id, string Name, MuscleGroup MuscleGroup);
