using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Repository;

// Интерфейс репозитория - контроллер зависит только от него, не от реализации
public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    void Add(BaseTask task);
}
