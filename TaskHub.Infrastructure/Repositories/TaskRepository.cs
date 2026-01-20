using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskHub.Application.Interfaces;
using TaskHub.Domain.Tasks.Entities;
using TaskHub.Infrastructure.Persistence;

namespace TaskHub.Infrastructure.Repositories
{
    public class TaskRepository(TaskHubDbContext context) : ITaskRepository
    {
        private readonly TaskHubDbContext _context = context;

        public async Task<IEnumerable<TaskItem>> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
        {
            var tasks = await _context.Tasks.AsNoTracking().Where(x => x.OwnerUserId == userId).ToListAsync(cancellationToken);

            return tasks;
        }
                        
        public async Task<TaskItem?> GetByIdAsync(Guid taskId, Guid userId, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.AsNoTracking().Where(x => x.Id == taskId && x.OwnerUserId == userId).FirstOrDefaultAsync(cancellationToken);

            return task;
        }

        public async Task<bool> RemoveAsync(Guid taskId, Guid userId, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks.Where(x => x.Id == taskId && x.OwnerUserId == userId).FirstOrDefaultAsync(cancellationToken);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                return true;
            }
            return false;
        }

        public async Task AddAsync(TaskItem item, CancellationToken cancellationToken)
        {
            await _context.Tasks.AddAsync(item, cancellationToken);
        }
    }
}
