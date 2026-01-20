using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskHub.Domain.Tasks.Entities;

namespace TaskHub.Infrastructure.Persistence
{
    public class TaskHubDbContext : DbContext
    {
        public TaskHubDbContext(DbContextOptions<TaskHubDbContext> dbContextOptions) :base(dbContextOptions)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

    }
}
