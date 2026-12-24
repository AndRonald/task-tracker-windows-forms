using task_tracker.Entities.Enums;

namespace task_tracker.Entities
{
    public class Task
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UserId { get; set; }
    }
}
