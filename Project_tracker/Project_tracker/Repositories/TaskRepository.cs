
using Microsoft.EntityFrameworkCore;
using Project_tracker.Data;
using Project_tracker.Models;
using Project_tracker.Repositories.Interfaces;

namespace Project_tracker.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        // Получение всех заданий проекта
        public async Task<List<TaskItem>> GetByProjectIdAsync(int projectId)
        {
            return await _context.Tasks
                .Include(t => t.AssignedUser)
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        // Получение задания по ID
        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        // Получение задания для редактирования
        public async Task<TaskItem?> GetForUpdateAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        // Проверка существования проекта
        public async Task<bool> ProjectExistsAsync(int projectId)
        {
            return await _context.Projects
                .AnyAsync(p => p.Id == projectId);
        }

        // Проверка существования пользователя
        public async Task<bool> UserExistsAsync(int userId)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == userId);
        }

        // Добавление задания
        public void Add(TaskItem task)
        {
            _context.Tasks.Add(task);
        }

        // Удаление задания
        public void Remove(TaskItem task)
        {
            _context.Tasks.Remove(task);
        }

        // Сохранение изменений
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
