using DailyTask.Service.Services.Models;
using FluentValidation;

namespace DailyTask.Service.Validators.MyTasks
{
    public class MyTaskUpdateModelValidator : AbstractValidator<MyTaskUpdateModel>
    {
        public MyTaskUpdateModelValidator()
        {
            RuleFor(t => t.Name).NotEmpty();
            RuleFor(t => t.Description).NotNull();
            RuleFor(t => t.Status).NotNull().IsInEnum().WithMessage("Invalid status");
        }
    }
}
