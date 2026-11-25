
using Project_tracker.Models;
using Project_tracker.Repositories.Interfaces;

namespace Project_tracker.BusinessLogic.Project
{
    public class ProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        // Получение всех проектов
        public async Task<List<Models.Project>> GetAllAsync()
        {
            return await _projectRepository.GetAllAsync();
        }

        // Получение одного проекта
        public async Task<Models.Project?> GetByIdAsync(int id)
        {
            return await _projectRepository.GetByIdAsync(id);
        }

        // Создание проекта
        public async Task<string?> CreateAsync(Models.Project project)
        {
            var error = await ValidateProjectAsync(project);

            if (error != null)
                return error;

            NormalizeDates(project);

            _projectRepository.Add(project);
            await _projectRepository.SaveChangesAsync();

            return null;
        }

        // Редактирование проекта
        public async Task<string?> UpdateAsync(
            int id, Models.Project updatedProject)
        {
            var project = await _projectRepository.GetForUpdateAsync(id);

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

            await _projectRepository.SaveChangesAsync();

            return null;
        }

        // Удаление проекта
        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _projectRepository.GetForUpdateAsync(id);

            if (project == null)
                return false;

            _projectRepository.Remove(project);
            await _projectRepository.SaveChangesAsync();

            return true;
        }

        // Проверка данных проекта
        private async Task<string?> ValidateProjectAsync(
            Models.Project project)
        {
            var ownerExists = await _projectRepository
                .OwnerExistsAsync(project.OwnerId);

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
