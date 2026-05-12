namespace GymTracker.Data.Repositories;

internal static class WorkoutLogSql
{
	public const string Select = """
		SELECT
			w."Id",
			w."ExerciseId",
			e."Name" AS "ExerciseName",
			e."MuscleGroup",
			w."Date",
			w."Notes",
			s."Id" AS "SetId",
			s."SetNumber",
			s."Load",
			s."Reps",
			s."Type"
		FROM "WorkoutLogs" w
		JOIN "Exercises" e ON e."Id" = w."ExerciseId"
		LEFT JOIN "WorkoutSets" s ON s."WorkoutLogId" = w."Id"
		""";

	public const string Order = """
		ORDER BY w."Date" DESC, w."Id" DESC, s."SetNumber";
		""";
}
