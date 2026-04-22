namespace GymTracker.Model;

public class WorkoutLog : Entity<int>
{
	public int ExerciseId { get; private set; }
	public DateTime Date { get; private set; }
	public string? Notes { get; private set; }
	public virtual Exercise Exercise { get; private set; } = null!;
	public virtual ICollection<WorkoutSet> Sets { get; private set; } = new List<WorkoutSet>();

	private WorkoutLog() { }

	public WorkoutLog(int exerciseId, DateTime date, string? notes = null)
	{
		ExerciseId = exerciseId;
		Date = date;
		Notes = notes;
	}
}
