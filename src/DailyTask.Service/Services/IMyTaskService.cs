using DailyTask.Domain.Enums;
using DailyTask.Service.Services.Models;

namespace DailyTask.Service.Services
{
    public interface IMyTaskService
    {
        Task CreateAsync(MyTaskCreateModel model);
        Task UpdateAsync(int id, MyTaskUpdateModel model);
        Task ChangeStatusAsync(int id, Status status);
        Task DeleteAsync(int id);
        Task<MyTaskViewModel> GetAsync(int id);
        Task<List<MyTaskViewModel>> GetAllAsync();
    }
}
