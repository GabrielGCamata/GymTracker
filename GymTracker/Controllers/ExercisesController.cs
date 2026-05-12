using GymTracker.Application.Abstractions;
using GymTracker.Application.Commands.Exercises;
using GymTracker.Application.Queries.Exercises;
using GymTracker.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExercisesController(
	IQueryHandler<GetAllExercisesQuery, IEnumerable<ExerciseDto>> getAllExercises,
	IQueryHandler<GetExerciseByIdQuery, ExerciseDto?> getExerciseById,
	ICommandHandler<CreateExerciseCommand, int> createExercise,
	ICommandHandler<UpdateExerciseCommand, bool> updateExercise,
	ICommandHandler<DeleteExerciseCommand, bool> deleteExercise) : ControllerBase
{
	[HttpGet]
	public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetAll(CancellationToken cancellationToken)
	{
		var exercises = await getAllExercises.HandleAsync(new GetAllExercisesQuery(), cancellationToken);
		return Ok(exercises);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<ExerciseDto>> GetById(int id, CancellationToken cancellationToken)
	{
		var exercise = await getExerciseById.HandleAsync(new GetExerciseByIdQuery(id), cancellationToken);
		if (exercise == null)
			return NotFound();

		return Ok(exercise);
	}

	[HttpPost]
	public async Task<ActionResult<ExerciseDto>> Create(CreateExerciseDto exerciseDto, CancellationToken cancellationToken)
	{
		int id;

		try
		{
			id = await createExercise.HandleAsync(
				new CreateExerciseCommand(exerciseDto.Name, exerciseDto.MuscleGroup),
				cancellationToken);
		}
		catch (ArgumentException ex)
		{
			return BadRequest(ex.Message);
		}

		var created = await getExerciseById.HandleAsync(new GetExerciseByIdQuery(id), cancellationToken);
		return CreatedAtAction(nameof(GetById), new { id = created!.Id }, created);
	}

	[HttpPut("{id}")]
	public async Task<ActionResult<ExerciseDto>> Update(int id, UpdateExerciseDto exerciseDto, CancellationToken cancellationToken)
	{
		bool updated;

		try
		{
			updated = await updateExercise.HandleAsync(
				new UpdateExerciseCommand(id, exerciseDto.Name, exerciseDto.MuscleGroup),
				cancellationToken);
		}
		catch (ArgumentException ex)
		{
			return BadRequest(ex.Message);
		}

		if (!updated)
			return NotFound();

		var result = await getExerciseById.HandleAsync(new GetExerciseByIdQuery(id), cancellationToken);
		return Ok(result);
	}

	[HttpDelete("{id}")]
	public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
	{
		var result = await deleteExercise.HandleAsync(new DeleteExerciseCommand(id), cancellationToken);
		if (!result)
			return NotFound();

		return NoContent();
	}
}
