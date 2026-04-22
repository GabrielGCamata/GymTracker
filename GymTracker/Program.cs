using GymTracker.Data;
using GymTracker.Interfaces.Services;
using GymTracker.Services;
using Microsoft.EntityFrameworkCore;

namespace GymTracker;

public class Program
{
	private static Task Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		// Add services to the container
		builder.Services.AddControllers();
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();

		// Database
		builder.Services.AddDbContext<AppDbContext>(options =>
			options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
				?? "Data Source=gymtracker.db"));

		// Services
		builder.Services.AddScoped<IExerciseService, ExerciseService>();
		builder.Services.AddScoped<IWorkoutLogService, WorkoutLogService>();

		// CORS
		builder.Services.AddCors(options =>
		{
			options.AddPolicy("Angular", policy =>
			{
				policy.WithOrigins("http://localhost:4200")
					  .AllowAnyHeader()
					  .AllowAnyMethod();
			});
		});

		var app = builder.Build();

		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		app.UseCors("Angular");

		app.UseAuthorization();

		app.MapControllers();

		using (var scope = app.Services.CreateScope())
		{
			var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
		}

		app.Run();
		return Task.CompletedTask;
	}
}