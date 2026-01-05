using ATSService.Application.DTOs;
using ATSService.Application.Services;
using ATSService.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ATSService.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TaskAssignmentsController : ControllerBase
{
    private readonly TaskAssignmentService _service;

    public TaskAssignmentsController(TaskAssignmentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var id = await _service.CreateTaskAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var task = await _service.GetTaskAsync(id);
        return task == null ? NotFound() : Ok(task);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, TaskStatus status)
    {
        await _service.UpdateStatusAsync(id, status);
        return NoContent();
    }
}
