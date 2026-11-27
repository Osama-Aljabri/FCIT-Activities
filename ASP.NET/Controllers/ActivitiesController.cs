using FCITActivities.Data;
using FCITActivities.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FCITActivities.Controllers
{
    public class ActivitiesController : Controller
    {
        private readonly FCITActivitiesContext _context;

        public ActivitiesController(FCITActivitiesContext context)
        {
            _context = context;
        }

        // READ: show all activities saved in SQL Server.
        public async Task<IActionResult> Index()
        {
            return View(await _context.Activities.ToListAsync());
        }

        public IActionResult SearchForm()
        {
            return View();
        }

        public async Task<IActionResult> ShowSearchFormResult(string SearchActivity)
        {
            if (SearchActivity == null || SearchActivity == "")
            {
                return View("Index", await _context.Activities.ToListAsync());
            }

            return View("Index", await _context.Activities
                .Where(j => j.Title.Contains(SearchActivity))
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var activity = await _context.Activities
                .FirstOrDefaultAsync(j => j.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            return View(activity);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Day,Time,Location")] Activity activity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(activity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(activity);
        }

        // UPDATE
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var activity = await _context.Activities.FindAsync(id);

            if (activity == null)
            {
                return NotFound();
            }

            return View(activity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Day,Time,Location")] Activity activity)
        {
            if (id != activity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(activity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(activity);
        }

        // DELETE (confirmation screen followed by POST).
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var activity = await _context.Activities
                .FirstOrDefaultAsync(j => j.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            return View(activity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var activity = await _context.Activities.FindAsync(id);

            if (activity != null)
            {
                _context.Activities.Remove(activity);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
