using GymTracker.Enums;

namespace GymTracker.Model;

public class Exercise : Entity<int>
{
	public string Name { get; private set; }
	public MuscleGroup MuscleGroup { get; private set; }
	public ICollection<WorkoutLog> WorkoutLogs { get; private set; } = [];

	private Exercise()
	{
		Name = string.Empty;
	}

	public Exercise(string name, MuscleGroup muscleGroup)
	{
		Name = name;
		MuscleGroup = muscleGroup;
	}

	public void SetWorkoutLogs(ICollection<WorkoutLog> workoutLogs)
	{
		WorkoutLogs = workoutLogs;
	}

	public void SetName(string name)
		=> Name = name;

	public void SetMuscleGroup(MuscleGroup muscleGroup)
		=> MuscleGroup = muscleGroup;
}
