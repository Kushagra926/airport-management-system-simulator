using ATSService.Domain.Entities;

namespace ATSService.Application.Interfaces;

public interface ITaskAssignmentRepository
{
    Task<TaskAssignment> GetByIdAsync(Guid Id);
    Task AddAsync(TaskAssignment task);
    Task UpdateAsync(TaskAssignment task);
}