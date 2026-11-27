using System.Security.Claims;
using BEFIT.Data;
using BEFIT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BEFIT.Controllers
{
    [Authorize]
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformedExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        private async Task PopulateDropdownsAsync(string userId, int? selectedSessionId = null, int? selectedExerciseTypeId = null)
        {
            var userSessions = await _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .Select(s => new
                {
                    s.Id,
                    Label = s.StartTime.ToString("yyyy-MM-dd HH:mm") + " – " + s.EndTime.ToString("HH:mm")
                })
                .ToListAsync();

            var exerciseTypes = await _context.ExerciseTypes
                .OrderBy(e => e.Name)
                .ToListAsync();

            ViewData["TrainingSessionId"] = new SelectList(userSessions, "Id", "Label", selectedSessionId);
            ViewData["ExerciseTypeId"] = new SelectList(exerciseTypes, "Id", "Name", selectedExerciseTypeId);
        }

        // Lista wykonanych ćwiczeń 
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var items = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.TrainingSession!.StartTime)
                .ThenBy(p => p.Id)
                .ToListAsync();

            return View(items);
        }

        // Szczegóły wykonanego ćwiczenia 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var item = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            if (item.UserId != userId)
            {
                return Forbid();
            }

            return View(item);
        }

        // Formularz dodawania wykonanego ćwiczenia
        public async Task<IActionResult> Create()
        {
            var userId = GetCurrentUserId();
            await PopulateDropdownsAsync(userId);
            return View(new PerformedExercise { Sets = 3, Reps = 10, Weight = 0 });
        }

        // Zapis wykonanego ćwiczenia 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] PerformedExercise performedExercise)
        {
            var userId = GetCurrentUserId();

            var ownsSession = await _context.TrainingSessions
                .AnyAsync(s => s.Id == performedExercise.TrainingSessionId && s.UserId == userId);

            if (!ownsSession)
            {
                ModelState.AddModelError(nameof(performedExercise.TrainingSessionId), "Możesz przypisać ćwiczenie wyłącznie do swojej sesji treningowej.");
            }

            performedExercise.UserId = userId;
            ModelState.Remove(nameof(PerformedExercise.UserId));

            if (ModelState.IsValid)
            {
                _context.Add(performedExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(userId, performedExercise.TrainingSessionId, performedExercise.ExerciseTypeId);
            return View(performedExercise);
        }

        // Formularz edycji własnego wykonanego ćwiczenia
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var item = await _context.PerformedExercises.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            if (item.UserId != userId)
            {
                return Forbid();
            }

            await PopulateDropdownsAsync(userId, item.TrainingSessionId, item.ExerciseTypeId);
            return View(item);
        }

        // Zapis edycji wykonanego ćwiczenia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TrainingSessionId,ExerciseTypeId,Weight,Sets,Reps")] PerformedExercise inputItem)
        {
            if (id != inputItem.Id)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var existingItem = await _context.PerformedExercises.FindAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            if (existingItem.UserId != userId)
            {
                return Forbid();
            }

            var ownsSession = await _context.TrainingSessions
                .AnyAsync(s => s.Id == inputItem.TrainingSessionId && s.UserId == userId);

            if (!ownsSession)
            {
                ModelState.AddModelError(nameof(inputItem.TrainingSessionId), "Możesz przypisać ćwiczenie wyłącznie do swojej sesji treningowej.");
            }

            ModelState.Remove(nameof(PerformedExercise.UserId));

            if (ModelState.IsValid)
            {
                existingItem.TrainingSessionId = inputItem.TrainingSessionId;
                existingItem.ExerciseTypeId = inputItem.ExerciseTypeId;
                existingItem.Weight = inputItem.Weight;
                existingItem.Sets = inputItem.Sets;
                existingItem.Reps = inputItem.Reps;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(userId, inputItem.TrainingSessionId, inputItem.ExerciseTypeId);
            return View(inputItem);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var item = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (item == null)
            {
                return NotFound();
            }

            if (item.UserId != userId)
            {
                return Forbid();
            }

            return View(item);
        }

        // Faktyczne usunięcie wpisu należącego do zalogowanego użytkownika
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            var item = await _context.PerformedExercises.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            if (item.UserId != userId)
            {
                return Forbid();
            }

            _context.PerformedExercises.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
