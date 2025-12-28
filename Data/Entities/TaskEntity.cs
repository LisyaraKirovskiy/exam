using System.ComponentModel.DataAnnotations;

namespace exam.Data.Entities
{
    public class TaskEntity
    {
        public int Id { get; set; }
        [MaxLength(50)]
        [MinLength(1)]
        [Required]
        public required string TaskTitle { get; set; }
        [MaxLength(800)]
        public string? TaskText { get; set; }
        [MinLength(1)]
        [MaxLength(3)]
        [Required]
        public required string Importance { get; set; }
        public DateTime DoAtTime { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public string TimeRemaining
        {
            get
            {
                var remaining = DoAtTime - DateTime.Now;
                if (remaining.TotalDays < 0)
                    return $"ПРОСРОЧЕНО";
                else if (remaining.TotalDays >= 1)
                    return $"{(int)remaining.TotalDays} дней";
                else if (remaining.TotalHours >= 1)
                    return $"{(int)remaining.TotalHours} часов";
                else
                    return $"{(int)remaining.TotalMinutes} минут";
            }
        }
    }
}
