using CodeFuelApi.Classes;
using CodeFuelApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CodeFuelApi.Controllers
{
    /// <summary>
    /// Контроллер регистрации и авторизации пользователей CodeFuel.
    /// </summary>
    [Route("/auth")]
    public class AuthController : Controller
    {
        private DatabaseManager databaseManager;

        public AuthController()
        {
            this.databaseManager = new DatabaseManager();
        }

        /// <summary>
        /// Авторизация пользователя и получение JWT-токена.
        /// </summary>
        [Route("login")]
        [HttpPost]
        public IActionResult Login([FromForm] string email, [FromForm] string password)
        {
            try
            {
                User? AuthUser = databaseManager.Users
                    .Where(x => x.Email == email && x.Password == password)
                    .FirstOrDefault();

                if (AuthUser == null)
                {
                    return StatusCode(401, "Неверный email или пароль");
                }

                string Token = JwtToken.Generate(AuthUser);

                return Ok(new
                {
                    token = Token,
                    name = AuthUser.Name,
                    email = AuthUser.Email,
                    role = AuthUser.Role
                });
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }

        /// <summary>
        /// Регистрация пользователя и получение JWT-токена.
        /// </summary>
        [Route("register")]
        [HttpPost]
        public IActionResult Register([FromForm] string name, [FromForm] string email, [FromForm] string password)
        {
            try
            {
                bool exists = databaseManager.Users.Any(x => x.Email == email);

                if (exists)
                {
                    return StatusCode(409, "Пользователь с таким email уже существует");
                }

                User user = new User()
                {
                    Name = name,
                    Email = email,
                    Password = password,
                    Role = "user",
                    DateCreate = DateTime.Now
                };

                databaseManager.Users.Add(user);
                databaseManager.SaveChanges();

                string Token = JwtToken.Generate(user);

                return Ok(new
                {
                    token = Token,
                    name = user.Name,
                    email = user.Email,
                    role = user.Role
                });
            }
            catch (Exception exp)
            {
                return StatusCode(501, exp.Message);
            }
        }
    }
}
