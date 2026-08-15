using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApp.Data;
using TaskApp.Models;

namespace TaskApp.Controllers
{
    public class TasksController : Controller
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Tasks (With Search, Filter, and Summary)
        public async Task<IActionResult> Index(string searchString, string statusFilter, string assigneeFilter)
        {
            var tasks = from t in _context.Tasks select t;

            // Filters & Search
            if (!string.IsNullOrEmpty(searchString))
                tasks = tasks.Where(t => t.Title.Contains(searchString));
            if (!string.IsNullOrEmpty(statusFilter))
                tasks = tasks.Where(t => t.Status == statusFilter);
            if (!string.IsNullOrEmpty(assigneeFilter))
                tasks = tasks.Where(t => t.AssigneeName.Contains(assigneeFilter));

            var taskList = await tasks.OrderBy(t => t.DueDate).ToListAsync();

            // Task Count Summary
            ViewBag.ToDoCount = await _context.Tasks.CountAsync(t => t.Status == "To Do");
            ViewBag.InProgressCount = await _context.Tasks.CountAsync(t => t.Status == "In Progress");
            ViewBag.DoneCount = await _context.Tasks.CountAsync(t => t.Status == "Done");

            return View(taskList);
        }

        // GET: Tasks/Create
        public IActionResult Create() => View();

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem task)
        {
            if (ModelState.IsValid)
            {
                _context.Add(task);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        // POST: Tasks/UpdateStatus
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                task.Status = newStatus;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Tasks/Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}