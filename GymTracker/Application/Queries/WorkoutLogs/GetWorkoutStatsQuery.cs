namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed record GetWorkoutStatsQuery(DateTime? StartDate, DateTime? EndDate);
