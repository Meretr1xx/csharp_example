
using Microsoft.EntityFrameworkCore;
using Project_tracker.Data;
using Project_tracker.Models;

namespace Project_tracker.BusinessLogic.Project
{
    public class ProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        // Получение всех проектов
        public async Task<List<Models.Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Owner)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();
        }

        // Получение одного проекта
        public async Task<Models.Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Создание проекта
        public async Task<string?> CreateAsync(Models.Project project)
        {
            var error = await ValidateProjectAsync(project);

            if (error != null)
                return error;

            NormalizeDates(project);

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return null;
        }

        // Редактирование проекта
        public async Task<string?> UpdateAsync(int id, Models.Project updatedProject)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return "Проект не найден.";

            var error = await ValidateProjectAsync(updatedProject);

            if (error != null)
                return error;

            NormalizeDates(updatedProject);

            project.Name = updatedProject.Name;
            project.Description = updatedProject.Description;
            project.StartDate = updatedProject.StartDate;
            project.EndDate = updatedProject.EndDate;
            project.OwnerId = updatedProject.OwnerId;

            await _context.SaveChangesAsync();

            return null;
        }

        // Удаление проекта
        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            return true;
        }

        // Проверка данных проекта
        private async Task<string?> ValidateProjectAsync(Models.Project project)
        {
            var ownerExists = await _context.Users
                .AnyAsync(u => u.Id == project.OwnerId);

            if (!ownerExists)
                return "Выберите существующего владельца проекта.";

            if (project.EndDate.HasValue &&
                project.EndDate.Value.Date < project.StartDate.Date)
            {
                return "Дата окончания не может быть раньше даты начала.";
            }

            return null;
        }

        // Подготовка дат для PostgreSQL
        private static void NormalizeDates(Models.Project project)
        {
            project.StartDate = DateTime.SpecifyKind(
                project.StartDate, DateTimeKind.Utc);

            if (project.EndDate.HasValue)
            {
                project.EndDate = DateTime.SpecifyKind(
                    project.EndDate.Value, DateTimeKind.Utc);
            }
        }
    }
}
