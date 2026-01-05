namespace ATSService.Application.DTOs;

public class CreateTaskDto
{
    public string FlightNumber { get; set; } = default!;
    public string TaskType { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int Priority { get; set; }
}