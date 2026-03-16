using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Repository;

// Реализация репозитория (обычный List)
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll() => _tasks.AsReadOnly();

    public BaseTask? GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(BaseTask task) => _tasks.Add(task);
}
