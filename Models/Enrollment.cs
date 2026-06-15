using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFuelApi.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CourseId { get; set; }

        public DateTime DateEnrollment { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public DateTime EnrolledAt { get; set; }
    }
}
