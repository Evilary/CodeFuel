using System.ComponentModel.DataAnnotations;

namespace CodeFuelApi.Dtos;

public class CourseResponse
{
    public uint Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public bool Status { get; set; }

    public int LessonsCount { get; set; }
}

public class CourseRequest
{
    [Required]
    [MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(180)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Level { get; set; } = "Начальный";

    public bool Status { get; set; } = true;
}
