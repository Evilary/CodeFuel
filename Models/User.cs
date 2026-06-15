using System.ComponentModel.DataAnnotations;

namespace CodeFuelApi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "user";

        public DateTime DateCreate { get; set; }

        public List<Enrollment>? Enrollments { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
