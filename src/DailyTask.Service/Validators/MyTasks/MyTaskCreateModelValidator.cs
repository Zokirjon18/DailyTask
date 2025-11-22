using DailyTask.Service.Services.Models;
using FluentValidation;

namespace DailyTask.Service.Validators.MyTasks
{
    public class MyTaskCreateModelValidator : AbstractValidator<MyTaskCreateModel>
    {
        public MyTaskCreateModelValidator()
        {
            RuleFor(t => t.Name).NotEmpty();
            RuleFor(t => t.Description).NotNull();
            RuleFor(t => t.Status).NotNull().IsInEnum().WithMessage("Invalid status");
        }
    }
}
