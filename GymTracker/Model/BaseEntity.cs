namespace GymTracker.Model;

public abstract class Entity<TId>
{
	public TId Id { get; protected set; } = default!;
	public DateTime CreatedAt { get; protected set; }

	protected Entity()
	{
		CreatedAt = DateTime.UtcNow;
	}
}
