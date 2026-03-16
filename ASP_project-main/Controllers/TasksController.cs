using Microsoft.AspNetCore.Mvc;
using TaskTrackerAPI.Models;
using TaskTrackerAPI.Repository;
using TaskTrackerAPI.Services;

namespace TaskTrackerAPI.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    // Dependency Injection: контроллер получает репозиторий через конструктор
    private readonly ITaskRepository _repository;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskRepository repository, ILogger<TasksController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET /api/tasks — получить все задачи
    [HttpGet]
    public IActionResult GetAll()
    {
        var tasks = _repository.GetAll();
        return Ok(tasks);
    }

    // GET /api/tasks/filter — демонстрация TaskFilterService
    [HttpGet("filter")]
    public IActionResult GetFiltered()
    {
        var tasks = _repository.GetAll();

        var highSeverityBugs = TaskFilterService.GetHighSeverityBugs(tasks);
        var totalHours = TaskFilterService.GetTotalEstimatedHours(tasks);

        return Ok(new
        {
            HighSeverityBugs = highSeverityBugs,
            TotalEstimatedHoursForFeatures = totalHours
        });
    }

    // POST /api/tasks/bug — создать новый баг-репорт
    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] CreateBugReportRequest request)
    {
        var task = new BugReportTask(request.Title, request.SeverityLevel);

        // Подписываемся на событие завершения задачи
        task.OnTaskCompleted += OnTaskCompletedHandler;

        _repository.Add(task);
        _logger.LogInformation("Created BugReportTask: {Id} - {Title}", task.Id, task.Title);

        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    // POST /api/tasks/feature — создать новый Feature Request
    [HttpPost("feature")]
    public IActionResult CreateFeature([FromBody] CreateFeatureRequest request)
    {
        var task = new FeatureRequestTask(request.Title, request.EstimatedHours);
        task.OnTaskCompleted += OnTaskCompletedHandler;

        _repository.Add(task);
        _logger.LogInformation("Created FeatureRequestTask: {Id} - {Title}", task.Id, task.Title);

        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    // PUT /api/tasks/{id}/complete — завершить задачу (триггерит событие)
    [HttpPut("{id}/complete")]
    public IActionResult CompleteTask(Guid id)
    {
        var task = _repository.GetById(id);

        if (task is null)
            return NotFound(new { Message = $"Task {id} not found" });

        if (task.IsCompleted)
            return BadRequest(new { Message = "Task is already completed" });

        // Подписываемся и вызываем - событие OnTaskCompleted сработает внутри
        task.OnTaskCompleted += OnTaskCompletedHandler;
        task.CompleteTask();

        return Ok(task);
    }

    // Обработчик события завершения задачи
    // В будущем здесь можно отправить сообщение в RabbitMQ
    private void OnTaskCompletedHandler(BaseTask task)
    {
        _logger.LogInformation(
            "[EVENT] Task completed! Id: {Id}, Title: {Title}, Type: {Type}",
            task.Id, task.Title, task.GetType().Name);

        // Здесь в будущем: _messageBus.Publish(new TaskCompletedEvent(task.Id));
    }
}
