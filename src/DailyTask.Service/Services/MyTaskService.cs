using DailyTask.DAL.UnitOfWorks;
using DailyTask.Domain.Entities;
using DailyTask.Domain.Enums;
using DailyTask.Service.Services.Models;
using FluentValidation;
using Marqa.Service.Exceptions;
using Marqa.Service.Extensions;
using Microsoft.EntityFrameworkCore;

namespace DailyTask.Service.Services
{
    public class MyTaskService(
        IUnitOfWork unitOfWork, 
        IValidator<MyTaskCreateModel> createValidator,
        IValidator<MyTaskUpdateModel> updateValidator) : IMyTaskService
    {
        public async Task CreateAsync(MyTaskCreateModel model)
        {
            await createValidator.EnsureValidatedAsync(model);

            unitOfWork.MyTasks.Insert(new MyTask
            {
                Name = model.Name,
                Description = model.Description,
                Status = model.Status
            });

            await unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, MyTaskUpdateModel model)
        {
            await updateValidator.EnsureValidatedAsync(model);

            var taskForUpdation = await unitOfWork.MyTasks.SelectAsync(t => t.Id == id)
                ?? throw new NotFoundException("Task not found");

            taskForUpdation.Name = model.Name;
            taskForUpdation.Description = model.Description;
            taskForUpdation.Status = model.Status;

            await unitOfWork.SaveChangesAsync();
        }

        public async Task ChangeStatusAsync(int id, Status status)
        {
            if (Enum.IsDefined(typeof(Status), status))
                throw new ArgumentIsNotValidException("Invalid status");

            var task = await unitOfWork.MyTasks.SelectAsync(t => t.Id == id)
                ?? throw new NotFoundException("Task not found");

            task.Status = status;

            await unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var task = await unitOfWork.MyTasks.SelectAsync(t => t.Id == id)
                 ?? throw new NotFoundException("Task not found");

            unitOfWork.MyTasks.MarkAsDeleted(task);

            await unitOfWork.SaveChangesAsync();
        }

        public async Task<MyTaskViewModel> GetAsync(int id)
        {
            var task = await unitOfWork.MyTasks.SelectAsync(t => t.Id == id)
                ?? throw new NotFoundException("Task not found");

            return new MyTaskViewModel
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                Status = task.Status
            };
        }

        public async Task<List<MyTaskViewModel>> GetAllAsync()
        {
             return await unitOfWork.MyTasks
                .SelectAllAsQueryable(t => !t.IsDeleted)
                .Select(t => new MyTaskViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    Status = t.Status
                })
                .ToListAsync();
        }
    }
}
