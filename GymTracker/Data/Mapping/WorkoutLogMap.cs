using GymTracker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Data.Mapping;

internal sealed class WorkoutLogMap : IEntityTypeConfiguration<WorkoutLog>
{
	public void Configure(EntityTypeBuilder<WorkoutLog> builder)
	{
		builder.HasKey(w => w.Id);
		builder.Property(w => w.CreatedAt).HasColumnType("timestamp without time zone");
		builder.Property(w => w.Date).HasColumnType("timestamp without time zone");

		builder.HasOne(w => w.Exercise)
			   .WithMany(e => e.WorkoutLogs)
			   .HasForeignKey(w => w.ExerciseId)
			   .OnDelete(DeleteBehavior.Cascade);

		builder.HasIndex(w => w.Date);
	}
}
