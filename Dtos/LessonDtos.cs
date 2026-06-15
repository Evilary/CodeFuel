using System.ComponentModel.DataAnnotations;

namespace CodeFuelApi.Dtos;

public class LessonResponse
{
    public uint Id { get; set; }

    public uint CourseId { get; set; }

    public string CourseTitle { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public uint Position { get; set; }

    public bool IsPublished { get; set; }
}

public class LessonRequest
{
    [Required]
    public uint CourseId { get; set; }

    [Required]
    [MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public uint Position { get; set; } = 1;

    public bool IsPublished { get; set; } = true;
}
