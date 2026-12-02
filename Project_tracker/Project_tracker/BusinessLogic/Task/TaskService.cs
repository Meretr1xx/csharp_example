
using Project_tracker.Models;
using Project_tracker.Repositories.Interfaces;

namespace Project_tracker.BusinessLogic.Tasks
{
    public class TaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        // Получение заданий конкретного проекта
        public async Task<List<TaskItem>> GetByProjectIdAsync(int projectId)
        {
            return await _taskRepository.GetByProjectIdAsync(projectId);
        }

        // Получение одного задания
        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _taskRepository.GetByIdAsync(id);
        }

        // Создание задания
        public async Task<string?> CreateAsync(TaskItem task)
        {
            var error = await ValidateTaskAsync(task);

            if (error != null)
                return error;

            task.CreatedAt = DateTime.UtcNow;
            NormalizeDates(task);

            _taskRepository.Add(task);
            await _taskRepository.SaveChangesAsync();

            return null;
        }

        // Редактирование задания
        public async Task<string?> UpdateAsync(int id, TaskItem updatedTask)
        {
            var task = await _taskRepository.GetForUpdateAsync(id);

            if (task == null)
                return "Задание не найдено.";

            var error = await ValidateTaskAsync(updatedTask);

            if (error != null)
                return error;

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Status = updatedTask.Status;
            task.Priority = updatedTask.Priority;
            task.DueDate = updatedTask.DueDate;
            task.ProjectId = updatedTask.ProjectId;
            task.AssignedUserId = updatedTask.AssignedUserId;

            NormalizeDates(task);

            await _taskRepository.SaveChangesAsync();

            return null;
        }

        // Удаление задания
        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _taskRepository.GetForUpdateAsync(id);

            if (task == null)
                return false;

            _taskRepository.Remove(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }

        // Изменение статуса исполнителем
        public async Task<string?> UpdateStatusAsync(int taskId, int userId, string status)
        {
            var task = await _taskRepository.GetForUpdateAsync(taskId);

            if (task == null)
                return "Задание не найдено.";

            // Проверяем, назначено ли задание этому исполнителю
            if (task.AssignedUserId != userId)
                return "Вы не можете изменять статус этого задания.";

            string[] allowedStatuses =
            {
        "To Do",
        "In Progress",
        "Done"
    };

            if (!allowedStatuses.Contains(status))
                return "Некорректный статус.";

            task.Status = status;

            await _taskRepository.SaveChangesAsync();

            return null;
        }

        // Проверка данных задания
        private async Task<string?> ValidateTaskAsync(TaskItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
                return "Введите название задания.";

            if (task.Title.Length < 3 || task.Title.Length > 200)
                return "Название должно содержать от 3 до 200 символов.";

            if (!await _taskRepository.ProjectExistsAsync(task.ProjectId))
                return "Выбранный проект не существует.";

            if (task.AssignedUserId.HasValue)
            {
                var userExists = await _taskRepository
                    .UserExistsAsync(task.AssignedUserId.Value);

                if (!userExists)
                    return "Выбранный исполнитель не существует.";
            }

            string[] allowedStatuses =
            {
                "To Do",
                "In Progress",
                "Done"
            };

            if (!allowedStatuses.Contains(task.Status))
                return "Некорректный статус задания.";

            string[] allowedPriorities =
            {
                "Low",
                "Medium",
                "High",
                "Blocker"
            };

            if (!allowedPriorities.Contains(task.Priority))
                return "Некорректный приоритет задания.";

            return null;
        }

        // Подготовка даты для PostgreSQL
        private static void NormalizeDates(TaskItem task)
        {
            if (task.DueDate.HasValue)
            {
                task.DueDate = DateTime.SpecifyKind(
                    task.DueDate.Value,
                    DateTimeKind.Utc
                );
            }
        }
    }
}

