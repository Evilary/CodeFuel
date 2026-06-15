namespace CodeFuelApi.Dtos;

public class EnrollmentResponse
{
    public uint Id { get; set; }

    public uint UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public uint CourseId { get; set; }

    public string CourseTitle { get; set; } = string.Empty;

    public DateTime EnrolledAt { get; set; }
}

public class EnrollmentRequest
{
    public uint UserId { get; set; }

    public uint CourseId { get; set; }
}
