using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs.Tasks;
using TaskManagement.Api.Exceptions;
using TaskManagement.Api.Services.Interfaces;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("GetByCriteria")]
    public async Task<ActionResult<List<TaskResponseDto>>>
        GetByCriteria([FromQuery] TaskCriteriaDto criteria)
    {
        var result = await _taskService.GetByCriteriaAsync(
            GetCurrentUserId(),
            criteria);

        return Ok(result);
    }

    [HttpGet("GetById/{id:long}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(
        long id)
    {
        var result = await _taskService.GetByIdAsync(
            GetCurrentUserId(),
            id);

        return Ok(result);
    }

    [HttpPost("Add")]
    public async Task<ActionResult<TaskResponseDto>> Add(
        [FromBody] CreateTaskDto dto)
    {
        var result = await _taskService.AddAsync(
            GetCurrentUserId(),
            dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<TaskResponseDto>> Update(
        [FromBody] UpdateTaskDto dto)
    {
        var result = await _taskService.UpdateAsync(
            GetCurrentUserId(),
            dto);

        return Ok(result);
    }

    [HttpDelete("Delete/{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        await _taskService.DeleteAsync(
            GetCurrentUserId(),
            id);

        return NoContent();
    }

    private long GetCurrentUserId()
    {
        var claim = User.FindFirst("UserId")?.Value;

        if (!long.TryParse(claim, out var userId)
            || userId <= 0)
        {
            throw new ApiException("Invalid user token.", 401);
        }

        return userId;
    }
}