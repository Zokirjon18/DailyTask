using DailyTask.Domain.Commons;
using DailyTask.Domain.Enums;

namespace DailyTask.Domain.Entities;

public class MyTask : Auditable
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; }
}
