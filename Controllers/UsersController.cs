using CodeFuelApi.Classes;
using Microsoft.AspNetCore.Mvc;

namespace CodeFuelApi.Controllers
{
    /// <summary>
    /// Контроллер для просмотра пользователей.
    /// </summary>
    [Route("/users")]
    public class UsersController : Controller
    {
        private DatabaseManager databaseManager;

        public UsersController()
        {
            this.databaseManager = new DatabaseManager();
        }

        /// <summary>
        /// Получение списка пользователей без паролей.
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

                var users = databaseManager.Users
                    .OrderBy(x => x.Id)
                    .Select(x => new
                    {
                        x.Id,
                        x.Name,
                        x.Email,
                        x.Role,
                        x.DateCreate
                    })
                    .ToList();

                return Ok(users);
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
