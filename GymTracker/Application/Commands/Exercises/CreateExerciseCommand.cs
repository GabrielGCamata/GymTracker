using GymTracker.Enums;

namespace GymTracker.Application.Commands.Exercises;

public sealed record CreateExerciseCommand(string Name, MuscleGroup MuscleGroup);
