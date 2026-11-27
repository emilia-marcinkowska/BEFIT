using System.Security.Claims; 
using BEFIT.Data;
using BEFIT.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BEFIT.Controllers
{
    // Cały kontroler wymaga zalogowania, a niezalogowany użytkownik zostanie przekierowany do logowania
    [Authorize]
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        // Lista sesji 
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var sessions = await _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();

            return View(sessions);
        }

        // Szczegóły sesji
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var session = await _context.TrainingSessions
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null)
            {
                return NotFound();
            }

            // Zabezpieczenie przed podejrzeniem cudzej sesji 
            if (session.UserId != userId)
            {
                return Forbid();
            }

            return View(session);
        }

        // Formularz tworzenia nowej sesji treningowej
        public IActionResult Create()
        {
            var now = DateTime.Now;
            var model = new TrainingSession
            {
                StartTime = now,
                EndTime = now.AddHours(1)
            };
            return View(model);
        }

        // Zapis nowej sesji 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StartTime,EndTime")] TrainingSession trainingSession)
        {
            if (trainingSession.EndTime <= trainingSession.StartTime)
            {
                ModelState.AddModelError(nameof(trainingSession.EndTime), "Czas zakończenia sesji musi być późniejszy niż czas rozpoczęcia.");
            }

            var userId = GetCurrentUserId();
            trainingSession.UserId = userId;
            ModelState.Remove(nameof(TrainingSession.UserId));

            if (ModelState.IsValid)
            {
                _context.Add(trainingSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(trainingSession);
        }

        // Formularz edycji własnej sesji treningowej
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var session = await _context.TrainingSessions.FindAsync(id);
            if (session == null)
            {
                return NotFound();
            }

            // Zabezpieczenie, że nie można edytować sesji innego użytkownika
            if (session.UserId != userId)
            {
                return Forbid();
            }

            return View(session);
        }

        // Zapis edycji sesji 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartTime,EndTime")] TrainingSession inputSession)
        {
            if (id != inputSession.Id)
            {
                return NotFound();
            }

            if (inputSession.EndTime <= inputSession.StartTime)
            {
                ModelState.AddModelError(nameof(inputSession.EndTime), "Czas zakończenia sesji musi być późniejszy niż czas rozpoczęcia.");
            }

            var userId = GetCurrentUserId();
            var existingSession = await _context.TrainingSessions.FindAsync(id);
            if (existingSession == null)
            {
                return NotFound();
            }

            // Blokada edycji wpisu innego użytkownika
            if (existingSession.UserId != userId)
            {
                return Forbid();
            }

            ModelState.Remove(nameof(TrainingSession.UserId));

            if (ModelState.IsValid)
            {
                existingSession.StartTime = inputSession.StartTime;
                existingSession.EndTime = inputSession.EndTime;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(inputSession);
        }

        // Formularz potwierdzenia usunięcia własnej sesji
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var session = await _context.TrainingSessions
                .FirstOrDefaultAsync(s => s.Id == id);
            if (session == null)
            {
                return NotFound();
            }

            if (session.UserId != userId)
            {
                return Forbid();
            }

            return View(session);
        }

        // Faktyczne usunięcie sesji należącej do zalogowanego użytkownika
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            var session = await _context.TrainingSessions.FindAsync(id);
            if (session == null)
            {
                return NotFound();
            }

            // Ponowna weryfikacja właściciela przed usunięciem
            if (session.UserId != userId)
            {
                return Forbid();
            }

            _context.TrainingSessions.Remove(session);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
