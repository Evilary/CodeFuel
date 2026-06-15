using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFuelApi.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }

        public int CourseId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public int Position { get; set; } = 1;

        public bool IsPublished { get; set; } = true;

        public DateTime DateCreate { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
