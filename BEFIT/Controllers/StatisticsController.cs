using System.Security.Claims;
using BEFIT.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BEFIT.Controllers
{
    public class ExerciseStatisticRow
    {
        public string ExerciseTypeName { get; set; } = string.Empty;
        public int ExecutionCount { get; set; }     // Ile razy ćwiczenie było wykonywane
        public int TotalReps { get; set; }          // Łączna liczba powtórzeń
        public double AverageWeight { get; set; }   // Przeciętne obciążenie
        public double MaxWeight { get; set; }       // Maksymalne obciążenie
    }

    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            // Bierzemy pod uwagę wyłącznie sesje treningowe z ostatnich 4 tygodni 
            var cutoffDate = DateTime.Now.AddDays(-28);

            var recentExercises = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.UserId == userId
                         && p.TrainingSession != null
                         && p.TrainingSession.StartTime >= cutoffDate)
                .ToListAsync();

            // Grupujemy po typie ćwiczenia 
            var stats = recentExercises
                .GroupBy(p => p.ExerciseType != null ? p.ExerciseType.Name : "Nieznany typ")
                .Select(group => new ExerciseStatisticRow
                {
                    ExerciseTypeName = group.Key,
                    ExecutionCount = group.Count(),
                    TotalReps = group.Sum(x => x.Sets * x.Reps),
                    AverageWeight = Math.Round(group.Average(x => x.Weight), 2),
                    MaxWeight = group.Max(x => x.Weight)
                })
                .OrderBy(s => s.ExerciseTypeName)
                .ToList();

            ViewData["CutoffDate"] = cutoffDate;
            return View(stats);
        }
    }
}
