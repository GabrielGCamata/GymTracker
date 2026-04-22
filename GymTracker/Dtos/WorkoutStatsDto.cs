namespace GymTracker.Dtos;

public sealed class WorkoutStatsDto
{
	public int TotalExercises { get; set; }
	public int WorkingSets { get; set; }
	public int FedeerSets { get; set; }
	public int WarmUpSets { get; set; }
	public float TotalVolume { get; set; }
	public float AverageLoad { get; set; }
}
