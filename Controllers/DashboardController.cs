using CodeFuelApi.Classes;
using Microsoft.AspNetCore.Mvc;

namespace CodeFuelApi.Controllers
{
    /// <summary>
    /// Контроллер для получения простой статистики проекта.
    /// </summary>
    [Route("/dashboard")]
    public class DashboardController : Controller
    {
        private DatabaseManager databaseManager;

        public DashboardController()
        {
            this.databaseManager = new DatabaseManager();
        }

        /// <summary>
        /// Получение количества основных записей в базе.
        /// </summary>
        [Route("get")]
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(new
                {
                    Users = databaseManager.Users.Count(),
                    Courses = databaseManager.Courses.Count(),
                    Lessons = databaseManager.Lessons.Count(),
                    Enrollments = databaseManager.Enrollments.Count()
                });
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }
    }
}
