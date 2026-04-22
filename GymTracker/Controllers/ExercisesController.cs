using GymTracker.Dtos;
using GymTracker.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController(IExerciseService exerciseService) : ControllerBase
{
	[HttpGet]
	public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetAll()
	{
		var exercises = await exerciseService.GetAllExercisesAsync();
		return Ok(exercises);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<ExerciseDto>> GetById(int id)
	{
		var exercise = await exerciseService.GetExerciseByIdAsync(id);
		if (exercise == null)
			return NotFound();

		return Ok(exercise);
	}

	[HttpPost]
	public async Task<ActionResult<ExerciseDto>> Create(ExerciseDto exerciseDto)
	{
		var created = await exerciseService.CreateExerciseAsync(exerciseDto);
		return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
	}

	[HttpPut("{id}")]
	public async Task<ActionResult<ExerciseDto>> Update(int id, ExerciseDto exerciseDto)
	{
		var updated = await exerciseService.UpdateExerciseAsync(id, exerciseDto);
		if (updated == null)
			return NotFound();

		return Ok(updated);
	}

	[HttpDelete("{id}")]
	public async Task<ActionResult> Delete(int id)
	{
		var result = await exerciseService.DeleteExerciseAsync(id);
		if (!result)
			return NotFound();

		return NoContent();
	}
}