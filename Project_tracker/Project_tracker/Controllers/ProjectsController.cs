using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_tracker.Data;
using Project_tracker.Models;
using Microsoft.AspNetCore.Authorization;
using Project_tracker.BusinessLogic.Project;

namespace Project_tracker.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ProjectService _projectService;

        public ProjectsController(
            AppDbContext context,
            ProjectService projectService)
        {
            _context = context;
            _projectService = projectService;
        }

        // GET: /Projects
        // Получаем список всех проектов
        // GET: /Projects
        public async Task<IActionResult> Index()
        {
            var projects = await _projectService.GetAllAsync();

            return View(projects);
        }

        // GET: /Projects/Details/1
        // Получаем один проект вместе с его задачами
        // GET: /Projects/Details/1
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var project = await _projectService.GetByIdAsync(id.Value);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // GET: /Projects/Create
        // GET: /Projects/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await LoadOwners();
            return View();
        }

        // POST: /Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                var error = await _projectService.CreateAsync(project);

                if (error == null)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, error);
            }

            await LoadOwners(project.OwnerId);
            return View(project);
        }


        // GET: /Projects/Edit/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var project = await _projectService.GetByIdAsync(id.Value);

            if (project == null)
                return NotFound();

            await LoadOwners(project.OwnerId);
            return View(project);
        }


        // POST: /Projects/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var error = await _projectService.UpdateAsync(id, project);

                if (error == null)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, error);
            }

            await LoadOwners(project.OwnerId);
            return View(project);
        }


        // GET: /Projects/Delete/1
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var project = await _projectService.GetByIdAsync(id.Value);

            if (project == null)
                return NotFound();

            return View(project);
        }


        // POST: /Projects/Delete/1

        // POST: /Projects/Delete/1
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _projectService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // Заполняем выпадающий список владельцев
        private async Task LoadOwners(int? selectedOwnerId = null)
        {
            var users = await _context.Users
                .OrderBy(u => u.Username)
                .ToListAsync();

            ViewBag.OwnerId = new SelectList(
                users,
                nameof(Project_tracker.Models.User.Id),
                nameof(Project_tracker.Models.User.Username),
                selectedOwnerId);
        }
    }
}
