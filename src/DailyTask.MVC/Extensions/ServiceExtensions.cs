using DailyTask.DAL.UnitOfWorks;
using DailyTask.Service.Services;
using DailyTask.Service.Validators.MyTasks;
using FluentValidation;

namespace DailyTask.MVC.Extensions;

public static class ServiceExtensions
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
        services.AddScoped<IMyTaskService, MyTaskService>();
        services.AddValidatorsFromAssemblyContaining<MyTaskCreateModelValidator>();
    }
}
