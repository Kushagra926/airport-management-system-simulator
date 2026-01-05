using ATSService.Domain.Enums;

namespace ATSService.Application.DTOs;

public class TaskDto
{
    public Guid Id { get; set; }
    public string FlightNumber { get; set; } = default!;
    public string TaskType { get; set; } = default!;
    public TaskStatus Status { get; set; }
    public int Priority { get; set; }
}
