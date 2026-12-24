using System.ComponentModel.DataAnnotations;
using TaskApi.Models.Enums;
using TaskApi.Repositories;

namespace TaskApi.Models
{
    public class Task : ISoftDeletable
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public string? DeletedByName { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
