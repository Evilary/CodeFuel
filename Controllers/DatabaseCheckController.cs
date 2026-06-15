using CodeFuelApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFuelApi.Controllers;

[ApiController]
[Route("api/database-check")]
public class DatabaseCheckController : ControllerBase
{
    private readonly CodeFuelDbContext _context;

    public DatabaseCheckController(CodeFuelDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> CheckConnection()
    {
        var usersCount = await _context.Users.CountAsync();
        var coursesCount = await _context.Courses.CountAsync();
        var lessonsCount = await _context.Lessons.CountAsync();
        var enrollmentsCount = await _context.Enrollments.CountAsync();

        return Ok(new
        {
            message = "Подключение к базе данных работает",
            users = usersCount,
            courses = coursesCount,
            lessons = lessonsCount,
            enrollments = enrollmentsCount
        });
    }
}
