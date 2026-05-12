namespace GymTracker.Application.Queries.WorkoutLogs;

public sealed record GetWorkoutLogsByDateRangeQuery(DateTime StartDate, DateTime EndDate);
