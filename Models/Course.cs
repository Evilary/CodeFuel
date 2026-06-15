using System.ComponentModel.DataAnnotations;

namespace CodeFuelApi.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string ShortDescription { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Level { get; set; } = "Начальный";

        public bool Status { get; set; } = true;

        public DateTime DateCreate { get; set; }

        public List<Lesson>? Lessons { get; set; }

        public List<Enrollment>? Enrollments { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
