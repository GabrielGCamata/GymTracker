using GymTracker.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymTracker.Data.Mapping;

internal sealed class ExerciseMap : IEntityTypeConfiguration<Exercise>
{
	public void Configure(EntityTypeBuilder<Exercise> builder)
	{
		builder.HasKey(e => e.Id);
		builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
		builder.Property(e => e.MuscleGroup).IsRequired().HasMaxLength(50);
		builder.HasIndex(e => e.Name);
	}
}
