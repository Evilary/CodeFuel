using CodeFuelApi.Classes;
using CodeFuelApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFuelApi.Controllers
{
    /// <summary>
    /// Контроллер для работы с уроками CodeFuel.
    /// </summary>
    [Route("/lessons")]
    public class LessonsController : Controller
    {
        private DatabaseManager databaseManager;

        public LessonsController()
        {
            this.databaseManager = new DatabaseManager();
        }

        /// <summary>
        /// Получение списка уроков.
        /// </summary>
        [Route("get")]
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var lessons = databaseManager.Lessons
                    .OrderBy(x => x.CourseId)
                    .ThenBy(x => x.Position)
                    .ToList();

                return Ok(lessons);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Получение уроков выбранного курса.
        /// </summary>
        [Route("by_course")]
        [HttpGet]
        public IActionResult ByCourse([FromQuery] int courseId)
        {
            try
            {
                var lessons = databaseManager.Lessons
                    .Where(x => x.CourseId == courseId)
                    .OrderBy(x => x.Position)
                    .ToList();

                return Ok(lessons);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Получение одного урока по идентификатору.
        /// </summary>
        [Route("get_one")]
        [HttpGet]
        public IActionResult GetOne([FromQuery] int id)
        {
            try
            {
                Lesson? lesson = databaseManager.Lessons
                    .Where(x => x.Id == id)
                    .FirstOrDefault();

                if (lesson == null)
                {
                    return StatusCode(404);
                }

                return Ok(lesson);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Создание урока.
        /// </summary>
        [Route("create")]
        [HttpPost]
        public IActionResult Create([FromBody] Lesson lesson)
        {
            try
            {
                if (!CheckAdmin())
                {
                    return StatusCode(403, "Недостаточно прав");
                }

                lesson.Id = 0;
                lesson.DateCreate = DateTime.Now;

                databaseManager.Lessons.Add(lesson);
                databaseManager.SaveChanges();

                return Ok(lesson);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Изменение урока.
        /// </summary>
        [Route("update")]
        [HttpPut]
        public IActionResult Update([FromBody] Lesson lesson)
        {
            try
            {
                if (!CheckAdmin())
                {
                    return StatusCode(403, "Недостаточно прав");
                }

                Lesson? oldLesson = databaseManager.Lessons
                    .Where(x => x.Id == lesson.Id)
                    .FirstOrDefault();

                if (oldLesson == null)
                {
                    return StatusCode(404);
                }

                oldLesson.CourseId = lesson.CourseId;
                oldLesson.Title = lesson.Title;
                oldLesson.Content = lesson.Content;
                oldLesson.Position = lesson.Position;
                oldLesson.IsPublished = lesson.IsPublished;

                databaseManager.SaveChanges();

                return Ok(oldLesson);
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Удаление урока.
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

                Lesson? lesson = databaseManager.Lessons
                    .Where(x => x.Id == id)
                    .FirstOrDefault();

                if (lesson == null)
                {
                    return StatusCode(404);
                }

                databaseManager.Lessons.Remove(lesson);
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
