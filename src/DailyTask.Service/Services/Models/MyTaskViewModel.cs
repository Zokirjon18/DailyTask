using DailyTask.Domain.Enums;

namespace DailyTask.Service.Services.Models
{
    public class MyTaskViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
    }
}