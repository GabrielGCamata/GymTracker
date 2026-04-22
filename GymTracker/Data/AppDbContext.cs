using GymTracker.Model;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<Exercise> Exercises => Set<Exercise>();
	public DbSet<WorkoutLog> WorkoutLogs => Set<WorkoutLog>();
	public DbSet<WorkoutSet> WorkoutSets => Set<WorkoutSet>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
		
		base.OnModelCreating(modelBuilder);
	}
}