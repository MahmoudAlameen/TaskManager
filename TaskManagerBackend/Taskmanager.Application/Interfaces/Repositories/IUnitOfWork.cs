using System;
using System.Collections.Generic;
using System.Text;

namespace Taskmanager.Application.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
