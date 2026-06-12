using CodeFuelApi.Classes.Database;
using CodeFuelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFuelApi.Classes
{
    public class DatabaseManager : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Lesson> Lessons { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        public DatabaseManager() => Database.EnsureCreated();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseMySql(Config.connection, Config.version);

        public void CreateStartData()
        {
            if (!Users.Any())
            {
                Users.Add(new User()
                {
                    Name = "Администратор",
                    Email = "admin@codefuel.local",
                    Password = "password",
                    Role = "admin",
                    DateCreate = DateTime.Now
                });

                Users.Add(new User()
                {
                    Name = "Студент Тестовый",
                    Email = "student@codefuel.local",
                    Password = "password",
                    Role = "user",
                    DateCreate = DateTime.Now
                });

                SaveChanges();
            }

            if (!Courses.Any())
            {
                Courses.Add(new Course()
                {
                    Title = "HTML и CSS",
                    Slug = "html-css",
                    ShortDescription = "Основы верстки и оформление веб-страниц.",
                    Description = "Курс знакомит с базовой структурой HTML, семантической разметкой и правилами стилизации в CSS.",
                    Level = "Начальный",
                    Status = true,
                    DateCreate = DateTime.Now
                });

                Courses.Add(new Course()
                {
                    Title = "JavaScript",
                    Slug = "javascript",
                    ShortDescription = "Динамика страницы и базовая логика на JS.",
                    Description = "Курс охватывает переменные, условия, циклы, функции и работу с DOM в браузере.",
                    Level = "Начальный",
                    Status = true,
                    DateCreate = DateTime.Now
                });

                Courses.Add(new Course()
                {
                    Title = "C#",
                    Slug = "csharp-basics",
                    ShortDescription = "Основы C# и объектно-ориентированного подхода.",
                    Description = "Курс включает переменные, условия, циклы, методы и основы ООП на C#.",
                    Level = "Средний",
                    Status = true,
                    DateCreate = DateTime.Now
                });

                SaveChanges();
            }

            if (!Lessons.Any())
            {
                Course htmlCourse = Courses.First(x => x.Slug == "html-css");
                Course jsCourse = Courses.First(x => x.Slug == "javascript");
                Course csharpCourse = Courses.First(x => x.Slug == "csharp-basics");

                Lessons.Add(new Lesson()
                {
                    CourseId = htmlCourse.Id,
                    Title = "Введение в HTML",
                    Content = "В этом уроке рассматривается структура HTML-документа и базовые теги.",
                    Position = 1,
                    IsPublished = true,
                    DateCreate = DateTime.Now
                });

                Lessons.Add(new Lesson()
                {
                    CourseId = jsCourse.Id,
                    Title = "Переменные и типы данных",
                    Content = "Рассмотрим let, const и основные типы в JavaScript.",
                    Position = 1,
                    IsPublished = true,
                    DateCreate = DateTime.Now
                });

                Lessons.Add(new Lesson()
                {
                    CourseId = csharpCourse.Id,
                    Title = "Основы C#",
                    Content = "Типы данных, переменные и базовые конструкции C#.",
                    Position = 1,
                    IsPublished = true,
                    DateCreate = DateTime.Now
                });

                SaveChanges();
            }

            if (!Enrollments.Any())
            {
                User student = Users.First(x => x.Email == "student@codefuel.local");
                Course htmlCourse = Courses.First(x => x.Slug == "html-css");

                Enrollments.Add(new Enrollment()
                {
                    UserId = student.Id,
                    CourseId = htmlCourse.Id,
                    DateEnrollment = DateTime.Now
                });

                SaveChanges();
            }
        }
    }
}
