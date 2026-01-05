using ATSService.Application.DTOs;
using ATSService.Application.Interfaces;
using ATSService.Domain.Entities;
using ATSService.Domain.Enums;

namespace ATSService.Application.Services;

public class TaskAssignmentService
{
    private readonly ITaskAssignmentRepository _repository;

    public TaskAssignmentService(ITaskAssignmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateTaskAsync(CreateTaskDto dto)
    {
        var task = new TaskAssignment(
            dto.FlightNumber,
            dto.TaskType,
            dto.Description,
            dto.Priority
        );

        await _repository.AddAsync(task);
        return task.Id;
    }

    public async Task<TaskDto?> GetTaskAsync(Guid id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null) return null;

        return new TaskDto
        {
            Id = task.Id,
            FlightNumber = task.FlightNumber,
            TaskType = task.TaskType,
            Status = task.Status,
            Priority = task.Priority
        };
    }

    public async Task UpdateStatusAsync(Guid id, TaskStatus status)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null)
            throw new InvalidOperationException("Task not found");

        task.UpdateStatus(status);
        await _repository.UpdateAsync(task);
    }
}
