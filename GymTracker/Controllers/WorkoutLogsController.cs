using GymTracker.Application.Abstractions;
using GymTracker.Application.Commands.WorkoutLogs;
using GymTracker.Application.Queries.WorkoutLogs;
using GymTracker.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutLogsController(
	IQueryHandler<GetAllWorkoutLogsQuery, IEnumerable<WorkoutLogDto>> getAllWorkoutLogs,
	IQueryHandler<GetWorkoutLogByIdQuery, WorkoutLogDto?> getWorkoutLogById,
	IQueryHandler<GetWorkoutLogsByExerciseQuery, IEnumerable<WorkoutLogDto>> getWorkoutLogsByExercise,
	IQueryHandler<GetWorkoutLogsByDateRangeQuery, IEnumerable<WorkoutLogDto>> getWorkoutLogsByDateRange,
	IQueryHandler<GetWorkoutStatsQuery, WorkoutStatsDto> getWorkoutStats,
	IQueryHandler<GetExerciseProgressQuery, IEnumerable<ExerciseProgressDto>> getExerciseProgress,
	ICommandHandler<CreateWorkoutLogCommand, int> createWorkoutLog,
	ICommandHandler<DeleteWorkoutLogCommand, bool> deleteWorkoutLog) : ControllerBase
{
	[HttpGet]
	public async Task<ActionResult<IEnumerable<WorkoutLogDto>>> GetAll(CancellationToken cancellationToken)
	{
		var logs = await getAllWorkoutLogs.HandleAsync(new GetAllWorkoutLogsQuery(), cancellationToken);
		return Ok(logs);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<WorkoutLogDto>> GetById(int id, CancellationToken cancellationToken)
	{
		var log = await getWorkoutLogById.HandleAsync(new GetWorkoutLogByIdQuery(id), cancellationToken);
		if (log == null)
			return NotFound();

		return Ok(log);
	}

	[HttpGet("exercise/{exerciseId}")]
	public async Task<ActionResult<IEnumerable<WorkoutLogDto>>> GetByExercise(int exerciseId, CancellationToken cancellationToken)
	{
		var logs = await getWorkoutLogsByExercise.HandleAsync(new GetWorkoutLogsByExerciseQuery(exerciseId), cancellationToken);
		return Ok(logs);
	}

	[HttpGet("date-range")]
	public async Task<ActionResult<IEnumerable<WorkoutLogDto>>> GetByDateRange(
		[FromQuery] DateTime startDate,
		[FromQuery] DateTime endDate,
		CancellationToken cancellationToken)
	{
		var logs = await getWorkoutLogsByDateRange.HandleAsync(
			new GetWorkoutLogsByDateRangeQuery(startDate, endDate),
			cancellationToken);

		return Ok(logs);
	}

	[HttpPost]
	public async Task<ActionResult<WorkoutLogDto>> Create(CreateWorkoutLogDto workoutLogDto, CancellationToken cancellationToken)
	{
		int id;

		try
		{
			id = await createWorkoutLog.HandleAsync(
				new CreateWorkoutLogCommand(
					workoutLogDto.ExerciseId,
					workoutLogDto.Date,
					workoutLogDto.Notes,
					workoutLogDto.Sets.Select(set => new CreateWorkoutSetCommandItem(
						set.SetNumber,
						set.Load,
						set.Reps,
						set.Type)).ToList()),
				cancellationToken);
		}
		catch (KeyNotFoundException ex)
		{
			return BadRequest(ex.Message);
		}
		catch (ArgumentException ex)
		{
			return BadRequest(ex.Message);
		}

		var created = await getWorkoutLogById.HandleAsync(new GetWorkoutLogByIdQuery(id), cancellationToken);
		return CreatedAtAction(nameof(GetById), new { id = created!.Id }, created);
	}

	[HttpDelete("{id}")]
	public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
	{
		var result = await deleteWorkoutLog.HandleAsync(new DeleteWorkoutLogCommand(id), cancellationToken);
		if (!result)
			return NotFound();

		return NoContent();
	}

	[HttpGet("stats")]
	public async Task<ActionResult<WorkoutStatsDto>> GetStats(
		[FromQuery] DateTime? startDate = null,
		[FromQuery] DateTime? endDate = null,
		CancellationToken cancellationToken = default)
	{
		var stats = await getWorkoutStats.HandleAsync(new GetWorkoutStatsQuery(startDate, endDate), cancellationToken);
		return Ok(stats);
	}

	[HttpGet("progress")]
	public async Task<ActionResult<IEnumerable<ExerciseProgressDto>>> GetProgress(CancellationToken cancellationToken)
	{
		var progress = await getExerciseProgress.HandleAsync(new GetExerciseProgressQuery(), cancellationToken);
		return Ok(progress);
	}
}
