using Microsoft.OpenApi.Models;
using TaskTrackerAPI.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Кастомизация Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Task Tracker API",
        Version = "v1",
        Description = """
            ## Микросервис управления задачами
            
            Позволяет создавать и отслеживать задачи двух типов:
            - 🔴 **BugReportTask** — баг-репорты с уровнем критичности
            - ✨ **FeatureRequestTask** — запросы на новые функции с оценкой времени
            
            ### Уровни критичности (SeverityLevel)
            | Значение | Уровень |
            |----------|---------|
            | 0 | Low |
            | 1 | Medium |
            | 2 | High |
            """,
        Contact = new OpenApiContact
        {
            Name = "Task Tracker Team",
            Email = "support@tasktracker.dev"
        }
    });
});

builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Tracker API v1");
        options.DocumentTitle = "Task Tracker API";
        options.DefaultModelsExpandDepth(1);
        options.DefaultModelExpandDepth(2);
        options.DisplayRequestDuration();       // показывает время выполнения запроса
        options.EnableFilter();                 // поиск по эндпоинтам
        options.InjectStylesheet("/swagger-ui/custom.css");
    });
}

app.UseStaticFiles();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
