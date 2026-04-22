using GymTracker.Dtos;
using GymTracker.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutLogsController(IWorkoutLogService workoutLogService) : ControllerBase
{
	[HttpGet]
	public async Task<ActionResult<IEnumerable<WorkoutLogDto>>> GetAll()
	{
		var logs = await workoutLogService.GetAllWorkoutLogsAsync();
		return Ok(logs);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<WorkoutLogDto>> GetById(int id)
	{
		var log = await workoutLogService.GetWorkoutLogByIdAsync(id);
		if (log == null)
			return NotFound();

		return Ok(log);
	}

	[HttpGet("exercise/{exerciseId}")]
	public async Task<ActionResult<IEnumerable<WorkoutLogDto>>> GetByExercise(int exerciseId)
	{
		var logs = await workoutLogService.GetWorkoutLogsByExerciseAsync(exerciseId);
		return Ok(logs);
	}

	[HttpGet("date-range")]
	public async Task<ActionResult<IEnumerable<WorkoutLogDto>>> GetByDateRange(
		[FromQuery] DateTime startDate,
		[FromQuery] DateTime endDate)
	{
		var logs = await workoutLogService.GetWorkoutLogsByDateRangeAsync(startDate, endDate);
		return Ok(logs);
	}

	[HttpPost]
	public async Task<ActionResult<WorkoutLogDto>> Create(CreateWorkoutLogDto workoutLogDto)
	{
		var created = await workoutLogService.CreateWorkoutLogAsync(workoutLogDto);
		return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
	}

	[HttpDelete("{id}")]
	public async Task<ActionResult> Delete(int id)
	{
		var result = await workoutLogService.DeleteWorkoutLogAsync(id);
		if (!result)
			return NotFound();

		return NoContent();
	}

	[HttpGet("stats")]
	public async Task<ActionResult<WorkoutStatsDto>> GetStats(
		[FromQuery] DateTime? startDate = null,
		[FromQuery] DateTime? endDate = null)
	{
		var stats = await workoutLogService.GetWorkoutStatsAsync(startDate, endDate);
		return Ok(stats);
	}

	[HttpGet("progress")]
	public async Task<ActionResult<IEnumerable<ExerciseProgressDto>>> GetProgress()
	{
		var progress = await workoutLogService.GetExerciseProgressAsync();
		return Ok(progress);
	}
}