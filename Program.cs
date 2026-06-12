using CodeFuelApi.Classes;

try
{
    DatabaseManager databaseManager = new DatabaseManager();
    databaseManager.CreateStartData();

    Console.WriteLine("База данных CodeFuel готова к работе.");
    Console.WriteLine("Пользователей: " + databaseManager.Users.Count());
    Console.WriteLine("Курсов: " + databaseManager.Courses.Count());
    Console.WriteLine("Уроков: " + databaseManager.Lessons.Count());
    Console.WriteLine("Записей на курсы: " + databaseManager.Enrollments.Count());
}
catch (Exception exp)
{
    Console.WriteLine("Не удалось выполнить подключение к базе данных.");
    Console.WriteLine(exp.Message);
    if (exp.InnerException != null)
        Console.WriteLine(exp.InnerException.Message);
}

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc(option => option.EnableEndpointRouting = true);
builder.Services.AddSwaggerGen(option => {
    option.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = "v1",
        Title = "CodeFuelApi"
    });

    string PathFile = Path.Combine(AppContext.BaseDirectory, "CodeFuelApi.xml");
    option.IncludeXmlComments(PathFile);
});

var app = builder.Build();
app.UseSwagger();
app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.UseSwaggerUI(c => {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CodeFuelApi");
});

app.Run();
