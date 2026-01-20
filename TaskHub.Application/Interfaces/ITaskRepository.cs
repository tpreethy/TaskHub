

using TaskHub.Domain.Tasks.Entities;

namespace TaskHub.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetByUserAsync(Guid userId,CancellationToken cancellationToken);
        Task<TaskItem?> GetByIdAsync(Guid taskId,Guid userId, CancellationToken cancellationToken);
        Task AddAsync(TaskItem item, CancellationToken cancellationToken);
        Task<bool> RemoveAsync(Guid taskId,Guid userId, CancellationToken cancellationToken);
    }
}
