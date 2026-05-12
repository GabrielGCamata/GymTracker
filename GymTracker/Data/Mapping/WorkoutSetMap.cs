using GymTracker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Data.Mapping;

internal sealed class WorkoutSetMap : IEntityTypeConfiguration<WorkoutSet>
{
	public void Configure(EntityTypeBuilder<WorkoutSet> builder)
	{
		builder.HasKey(s => s.Id);
		builder.Property(s => s.CreatedAt).HasColumnType("timestamp without time zone");

		builder.HasOne(s => s.WorkoutLog)
			   .WithMany(w => w.Sets)
			   .HasForeignKey(s => s.WorkoutLogId)
			   .OnDelete(DeleteBehavior.Cascade);

		builder.Property(s => s.Type);
	}
}
