using DailyTask.DAL.Contexts;
using DailyTask.DAL.Repositories;
using DailyTask.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace DailyTask.DAL.UnitOfWorks
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public IRepository<MyTask> MyTasks { get; } = new Repository<MyTask>(context);

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await context.Database.BeginTransactionAsync();
        }

        public void Dispose()
        {
            context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
