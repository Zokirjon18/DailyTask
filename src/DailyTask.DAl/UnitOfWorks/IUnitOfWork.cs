using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DailyTask.DAL.Repositories;
using DailyTask.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace DailyTask.DAL.UnitOfWorks
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<MyTask> MyTasks { get; }

        Task SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
