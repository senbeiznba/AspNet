# Task Tracker API

Микросервис управления задачами (Midterm Assignment) на ASP.NET Core 8.

## Структура проекта

```
TaskTrackerAPI/
├── Models/
│   ├── BaseTask.cs           # Абстрактный класс с событием OnTaskCompleted
│   ├── BugReportTask.cs      # Наследник с SeverityLevel
│   ├── FeatureRequestTask.cs # Наследник с EstimatedHours
│   └── Requests.cs           # DTO Records для запросов
├── Repository/
│   ├── ITaskRepository.cs            # Интерфейс (для DI)
│   └── InMemoryTaskRepository.cs     # Реализация (хранение в List)
├── Services/
│   └── TaskFilterService.cs  # Статический класс с LINQ-фильтрами
├── Controllers/
│   └── TasksController.cs    # Web API контроллер
├── Program.cs                # Точка входа + регистрация DI
├── Dockerfile                # Multi-stage build
├── docker-compose.yml        # Запуск через Docker Compose
└── Block3_Integration_Answer.txt  # Ответ на вопрос об интеграции
```

## Запуск локально

```bash
dotnet run
# Swagger UI: http://localhost:5000/swagger
```

## Запуск через Docker

```bash
docker-compose up --build
# API доступен на: http://localhost:8080
```

## Примеры запросов

### Создать баг-репорт
```http
POST /api/tasks/bug
Content-Type: application/json

{
  "title": "Login button not working",
  "severityLevel": 2
}
```
> SeverityLevel: 0 = Low, 1 = Medium, 2 = High

### Создать Feature Request
```http
POST /api/tasks/feature
Content-Type: application/json

{
  "title": "Add dark mode",
  "estimatedHours": 8.5
}
```

### Получить все задачи
```http
GET /api/tasks
```

### Завершить задачу
```http
PUT /api/tasks/{id}/complete
```

### Получить отфильтрованные задачи (LINQ демо)
```http
GET /api/tasks/filter
```
Возвращает High severity незавершённые баги + сумму часов feature requests.
