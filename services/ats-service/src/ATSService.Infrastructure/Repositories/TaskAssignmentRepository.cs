using ATSService.Application.Interfaces;
using ATSService.Domain.Entities;
using ATSService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ATSService.Infrastructure.Repositories;

public class TaskAssignmentRepository : ITaskAssignmentRepository
{
    private readonly AppDbContext _context;

    public TaskAssignmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(TaskAssignment task)
    {
        _context.TaskAssignments.Add(task);
        await _context.SaveChangesAsync();
    }

    public async Task<TaskAssignment?> GetByIdAsync(Guid id)
    {
        return await _context.TaskAssignments.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task UpdateAsync(TaskAssignment task)
    {
        _context.TaskAssignments.Update(task);
        await _context.SaveChangesAsync();
    }
}
