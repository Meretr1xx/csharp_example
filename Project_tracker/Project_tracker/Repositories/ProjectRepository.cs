
using Microsoft.EntityFrameworkCore;
using Project_tracker.Data;
using Project_tracker.Models;
using Project_tracker.Repositories.Interfaces;

namespace Project_tracker.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _context;

        public ProjectRepository(AppDbContext context)
        {
            _context = context;
        }

        // Получение всех проектов
        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Owner)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();
        }

        // Получение проекта по ID
        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Получение проекта для редактирования
        public async Task<Project?> GetForUpdateAsync(int id)
        {
            return await _context.Projects.FindAsync(id);
        }

        // Проверка существования владельца
        public async Task<bool> OwnerExistsAsync(int ownerId)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == ownerId);
        }

        // Добавление проекта
        public void Add(Project project)
        {
            _context.Projects.Add(project);
        }

        // Удаление проекта
        public void Remove(Project project)
        {
            _context.Projects.Remove(project);
        }

        // Сохранение изменений
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
