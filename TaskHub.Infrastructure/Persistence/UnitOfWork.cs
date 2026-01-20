using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskHub.Application.Interfaces;

namespace TaskHub.Infrastructure.Persistence
{
    public sealed class UnitOfWork(TaskHubDbContext context) : IUnitOfWork
    {
        private readonly TaskHubDbContext _context = context;
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

    }
}
