using CodeFuelApi.Classes;
using CodeFuelApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFuelApi.Controllers
{
    /// <summary>
    /// Контроллер для работы с курсами CodeFuel.
    /// </summary>
    [Route("/courses")]
    public class CoursesController : Controller
    {
        private DatabaseManager databaseManager;

        public CoursesController()
        {
            this.databaseManager = new DatabaseManager();
        }

        /// <summary>
        /// Получение списка курсов.
        /// </summary>
        [Route("get")]
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var courses = databaseManager.Courses
                    .OrderBy(x => x.Id)
                    .ToList();

                return Ok(courses);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Получение одного курса по идентификатору.
        /// </summary>
        [Route("get_one")]
        [HttpGet]
        public IActionResult GetOne([FromQuery] int id)
        {
            try
            {
                Course? course = databaseManager.Courses
                    .Where(x => x.Id == id)
                    .FirstOrDefault();

                if (course == null)
                {
                    return StatusCode(404);
                }

                return Ok(course);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Поиск курсов по названию или краткому описанию.
        /// </summary>
        [Route("search")]
        [HttpGet]
        public IActionResult Search([FromQuery] string text = "")
        {
            try
            {
                var courses = databaseManager.Courses
                    .Where(x => x.Title.Contains(text) || x.ShortDescription.Contains(text))
                    .OrderBy(x => x.Id)
                    .ToList();

                return Ok(courses);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Создание курса.
        /// </summary>
        [Route("create")]
        [HttpPost]
        public IActionResult Create([FromBody] Course course)
        {
            try
            {
                if (!CheckAdmin())
                {
                    return StatusCode(403, "Недостаточно прав");
                }

                course.Id = 0;
                course.DateCreate = DateTime.Now;

                databaseManager.Courses.Add(course);
                databaseManager.SaveChanges();

                return Ok(course);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Изменение курса.
        /// </summary>
        [Route("update")]
        [HttpPut]
        public IActionResult Update([FromBody] Course course)
        {
            try
            {
                if (!CheckAdmin())
                {
                    return StatusCode(403, "Недостаточно прав");
                }

                Course? oldCourse = databaseManager.Courses
                    .Where(x => x.Id == course.Id)
                    .FirstOrDefault();

                if (oldCourse == null)
                {
                    return StatusCode(404);
                }

                oldCourse.Title = course.Title;
                oldCourse.Slug = course.Slug;
                oldCourse.ShortDescription = course.ShortDescription;
                oldCourse.Description = course.Description;
                oldCourse.Level = course.Level;
                oldCourse.Status = course.Status;

                databaseManager.SaveChanges();

                return Ok(oldCourse);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Удаление курса.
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

                Course? course = databaseManager.Courses
                    .Where(x => x.Id == id)
                    .FirstOrDefault();

                if (course == null)
                {
                    return StatusCode(404);
                }

                databaseManager.Courses.Remove(course);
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
