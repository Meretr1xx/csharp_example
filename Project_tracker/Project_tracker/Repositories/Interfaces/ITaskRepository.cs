
using Project_tracker.Models;

namespace Project_tracker.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        // Получение всех заданий проекта
        Task<List<TaskItem>> GetByProjectIdAsync(int projectId);

        // Получение задания по ID
        Task<TaskItem?> GetByIdAsync(int id);

        // Получение задания для редактирования
        Task<TaskItem?> GetForUpdateAsync(int id);

        // Проверка существования проекта
        Task<bool> ProjectExistsAsync(int projectId);

        // Проверка существования пользователя
        Task<bool> UserExistsAsync(int userId);

        // Добавление задания
        void Add(TaskItem task);

        // Удаление задания
        void Remove(TaskItem task);

        // Сохранение изменений
        Task SaveChangesAsync();
    }
}
