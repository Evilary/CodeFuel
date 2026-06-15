using CodeFuelApi.Classes;
using CodeFuelApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFuelApi.Controllers
{
    /// <summary>
    /// Контроллер для работы с записями пользователей на курсы.
    /// </summary>
    [Route("/enrollments")]
    public class EnrollmentsController : Controller
    {
        private DatabaseManager databaseManager;

        public EnrollmentsController()
        {
            this.databaseManager = new DatabaseManager();
        }

        /// <summary>
        /// Получение всех записей на курсы.
        /// </summary>
        [Route("get")]
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                if (!CheckAdmin())
                {
                    return StatusCode(403, "Недостаточно прав");
                }

                var enrollments = databaseManager.Enrollments
                    .OrderBy(x => x.Id)
                    .Select(x => new
                    {
                        x.Id,
                        x.UserId,
                        x.CourseId,
                        x.DateEnrollment
                    })
                    .ToList();

                return Ok(enrollments);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Получение записей выбранного пользователя.
        /// </summary>
        [Route("by_user")]
        [HttpGet]
        public IActionResult ByUser([FromQuery] int userId)
        {
            try
            {
                var enrollments = databaseManager.Enrollments
                    .Where(x => x.UserId == userId)
                    .OrderBy(x => x.Id)
                    .ToList();

                return Ok(enrollments);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Создание записи пользователя на курс.
        /// </summary>
        [Route("create")]
        [HttpPost]
        public IActionResult Create([FromForm] int userId, [FromForm] int courseId)
        {
            try
            {
                bool exists = databaseManager.Enrollments
                    .Any(x => x.UserId == userId && x.CourseId == courseId);

                if (exists)
                {
                    return StatusCode(409, "Пользователь уже записан на курс");
                }

                Enrollment enrollment = new Enrollment()
                {
                    UserId = userId,
                    CourseId = courseId,
                    DateEnrollment = DateTime.Now
                };

                databaseManager.Enrollments.Add(enrollment);
                databaseManager.SaveChanges();

                return Ok(enrollment);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Удаление записи на курс.
        /// </summary>
        [Route("delete")]
        [HttpDelete]
        public IActionResult Delete([FromForm] int id)
        {
            try
            {
                if (!CheckAdmin())
                {
                    return StatusCode(403, "Недостаточно прав");
                }

                Enrollment? enrollment = databaseManager.Enrollments
                    .Where(x => x.Id == id)
                    .FirstOrDefault();

                if (enrollment == null)
                {
                    return StatusCode(404);
                }

                databaseManager.Enrollments.Remove(enrollment);
                databaseManager.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        private bool CheckAdmin()
        {
            string token = Request.Headers["token"].ToString();
            int? userId = JwtToken.GetUserIdFromToken(token);

            if (userId == null)
            {
                return false;
            }

            return databaseManager.Users.Any(x => x.Id == userId && x.Role == "admin");
        }
    }
}
