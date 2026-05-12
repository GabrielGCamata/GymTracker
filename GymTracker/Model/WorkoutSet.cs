using GymTracker.Enums;

namespace GymTracker.Model;

public class WorkoutSet : Entity<int>
{
	public int WorkoutLogId { get; private set; }
	public int SetNumber { get; private set; }
	public float Load { get; private set; }
	public int Reps { get; private set; }
	public SetType Type { get; private set; }
	public virtual WorkoutLog WorkoutLog { get; private set; } = null!;

	private WorkoutSet() { }

	public WorkoutSet(int setNumber, float load, int reps, SetType type)
	{
		SetNumber = setNumber;
		Load = load;
		Reps = reps;
		Type = type;
	}

	public WorkoutSet(int workoutLogId, int setNumber, float load, int reps, SetType type)
	{
		WorkoutLogId = workoutLogId;
		SetNumber = setNumber;
		Load = load;
		Reps = reps;
		Type = type;
	}
}
