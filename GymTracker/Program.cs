using GymTracker.Data;
using GymTracker.Application.Abstractions;
using GymTracker.Application.Commands.Exercises;
using GymTracker.Application.Commands.WorkoutLogs;
using GymTracker.Application.Queries.Exercises;
using GymTracker.Application.Queries.WorkoutLogs;
using GymTracker.Application.Abstractions.Repositories;
using GymTracker.Dtos;
using GymTracker.Data.Repositories;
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
			options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
		builder.Services.AddSingleton<IDbConnectionFactory, PostgresConnectionFactory>();
		builder.Services.AddScoped<IExerciseReadRepository, ExerciseReadRepository>();
		builder.Services.AddScoped<IExerciseWriteRepository, ExerciseWriteRepository>();
		builder.Services.AddScoped<IWorkoutLogReadRepository, WorkoutLogReadRepository>();
		builder.Services.AddScoped<IWorkoutLogWriteRepository, WorkoutLogWriteRepository>();

		// CQRS - write side
		builder.Services.AddScoped<ICommandHandler<CreateExerciseCommand, int>, CreateExerciseCommandHandler>();
		builder.Services.AddScoped<ICommandHandler<UpdateExerciseCommand, bool>, UpdateExerciseCommandHandler>();
		builder.Services.AddScoped<ICommandHandler<DeleteExerciseCommand, bool>, DeleteExerciseCommandHandler>();
		builder.Services.AddScoped<ICommandHandler<CreateWorkoutLogCommand, int>, CreateWorkoutLogCommandHandler>();
		builder.Services.AddScoped<ICommandHandler<DeleteWorkoutLogCommand, bool>, DeleteWorkoutLogCommandHandler>();

		// CQRS - read side
		builder.Services.AddScoped<IQueryHandler<GetAllExercisesQuery, IEnumerable<ExerciseDto>>, GetAllExercisesQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetExerciseByIdQuery, ExerciseDto?>, GetExerciseByIdQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetAllWorkoutLogsQuery, IEnumerable<WorkoutLogDto>>, GetAllWorkoutLogsQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetWorkoutLogByIdQuery, WorkoutLogDto?>, GetWorkoutLogByIdQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetWorkoutLogsByExerciseQuery, IEnumerable<WorkoutLogDto>>, GetWorkoutLogsByExerciseQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetWorkoutLogsByDateRangeQuery, IEnumerable<WorkoutLogDto>>, GetWorkoutLogsByDateRangeQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetWorkoutStatsQuery, WorkoutStatsDto>, GetWorkoutStatsQueryHandler>();
		builder.Services.AddScoped<IQueryHandler<GetExerciseProgressQuery, IEnumerable<ExerciseProgressDto>>, GetExerciseProgressQueryHandler>();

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

		app.Run();
		return Task.CompletedTask;
	}
}
