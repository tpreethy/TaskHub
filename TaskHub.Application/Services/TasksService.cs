using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskHub.Application.DTOs.Tasks;
using TaskHub.Application.Interfaces;
using TaskHub.Domain.Tasks.Entities;

namespace TaskHub.Application.Services
{
    public class TasksService(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        private readonly ITaskRepository _tasksRepository = taskRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<TaskResponse>> GetTasksAsync(Guid userId, CancellationToken cancellationToken)
        {
            var tasks = await _tasksRepository.GetByUserAsync(userId, cancellationToken);
            return tasks.Select(task => new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt
            }).ToList();
        }

        public async Task<TaskResponse> CreateTaskAsync(Guid userId, string title, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty.",nameof(title));
            }
            var taskItem = new TaskItem { Id = Guid.NewGuid(),Title = title.Trim(), OwnerUserId = userId,CreatedAt= DateTime.UtcNow,IsCompleted = false };
            await _tasksRepository.AddAsync(taskItem, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new TaskResponse{Id = taskItem.Id, Title = taskItem.Title,IsCompleted = taskItem.IsCompleted, CreatedAt = taskItem.CreatedAt};
        }

        public async Task<bool> DeleteTaskAsync(Guid userId,Guid taskId,CancellationToken cancellationToken)
        {
            var result = await _tasksRepository.RemoveAsync(taskId,userId, cancellationToken);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            return result;
        }
    }
}
