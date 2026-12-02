
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_tracker.BusinessLogic.Tasks;
using Project_tracker.Data;
using Project_tracker.Models;

namespace Project_tracker.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly TaskService _taskService;
        private readonly AppDbContext _context;

        public TasksController(
            TaskService taskService,
            AppDbContext context)
        {
            _taskService = taskService;
            _context = context;
        }

        // GET: /Tasks/Index/1
        public async Task<IActionResult> Index(int projectId)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
                return NotFound();

            ViewBag.ProjectId = projectId;
            ViewBag.ProjectName = project.Name;

            var tasks = await _taskService
                .GetByProjectIdAsync(projectId);

            return View(tasks);
        }

        // GET: /Tasks/Create?projectId=1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(int projectId)
        {
            var project = await _context.Projects
                .FindAsync(projectId);

            if (project == null)
                return NotFound();

            await LoadUsers();

            ViewBag.ProjectId = projectId;
            ViewBag.ProjectName = project.Name;

            var task = new TaskItem
            {
                ProjectId = projectId
            };

            return View(task);
        }

        // POST: /Tasks/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            ModelState.Remove(nameof(TaskItem.Project));

            if (ModelState.IsValid)
            {
                var error = await _taskService.CreateAsync(task);

                if (error == null)
                    return RedirectToAction(
                        nameof(Index),
                        new { projectId = task.ProjectId });

                ModelState.AddModelError("", error);
            }

            await LoadUsers(task.AssignedUserId);

            var project = await _context.Projects
                .FindAsync(task.ProjectId);

            ViewBag.ProjectName = project?.Name;

            return View(task);
        }

        // GET: /Tasks/Edit/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            await LoadUsers(task.AssignedUserId);

            return View(task);
        }

        // POST: /Tasks/Edit/1
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem task)
        {
            if (id != task.Id)
                return NotFound();

            ModelState.Remove(nameof(TaskItem.Project));

            if (ModelState.IsValid)
            {
                var error = await _taskService.UpdateAsync(id, task);

                if (error == null)
                    return RedirectToAction(
                        nameof(Index),
                        new { projectId = task.ProjectId });

                ModelState.AddModelError("", error);
            }

            await LoadUsers(task.AssignedUserId);

            return View(task);
        }

        // GET: /Tasks/Delete/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return View(task);
        }

        // POST: /Tasks/Delete/1
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            int projectId = task.ProjectId;

            await _taskService.DeleteAsync(id);

            return RedirectToAction(
                nameof(Index),
                new { projectId });
        }

        // Изменение статуса исполнителем
        [Authorize(Roles = "Developer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var userIdValue = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
                return Forbid();

            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            var error = await _taskService.UpdateStatusAsync(
                id, userId, status);

            if (error != null)
                return Forbid();

            return RedirectToAction(
                nameof(Index),
                new { projectId = task.ProjectId });
        }

        // Заполнение списка исполнителей
        private async Task LoadUsers(int? selectedUserId = null)
        {
            var users = await _context.Users
                .OrderBy(u => u.Username)
                .ToListAsync();

            ViewBag.AssignedUserId = new SelectList(
                users,
                "Id",
                "Username",
                selectedUserId);
        }   
    }
}
