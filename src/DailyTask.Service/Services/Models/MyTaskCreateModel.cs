using DailyTask.Domain.Enums;

namespace DailyTask.Service.Services.Models
{
    public class MyTaskCreateModel
    {
        public string Name { get; set; }
        public string Description { get; set; } 
        public Status Status { get; set; }
    }
}