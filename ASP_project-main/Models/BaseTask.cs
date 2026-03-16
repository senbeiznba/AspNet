namespace TaskTrackerAPI.Models;

// Делегат для события завершения задачи
public delegate void TaskCompletedEventHandler(BaseTask task);

public abstract class BaseTask
{
    // Id и CreatedAt - только init (задаются при создании, изменить нельзя)
    public Guid Id { get; init; }
    public DateTime CreatedAt { get; init; }

    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; private set; }

    // Событие, которое срабатывает при завершении задачи
    public event TaskCompletedEventHandler? OnTaskCompleted;

    protected BaseTask()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    // Метод завершения задачи - триггерит событие
    public void CompleteTask()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke(this); // вызываем событие
        }
    }
}
