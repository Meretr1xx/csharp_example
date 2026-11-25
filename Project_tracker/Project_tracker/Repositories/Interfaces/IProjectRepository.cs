
using Project_tracker.Models;

namespace Project_tracker.Repositories.Interfaces
{
    public interface IProjectRepository
    {
        // Получение всех проектов
        Task<List<Project>> GetAllAsync();

        // Получение проекта по ID
        Task<Project?> GetByIdAsync(int id);

        // Получение проекта для редактирования
        Task<Project?> GetForUpdateAsync(int id);

        // Проверка существования владельца
        Task<bool> OwnerExistsAsync(int ownerId);

        // Добавление проекта
        void Add(Project project);

        // Удаление проекта
        void Remove(Project project);

        // Сохранение изменений
        Task SaveChangesAsync();
    }
}
