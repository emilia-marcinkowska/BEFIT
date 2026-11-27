using System.Collections.Generic;
using BEFIT.Models; 
using Microsoft.AspNetCore.Identity; 
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore; 

namespace BEFIT.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        // Konstruktor przyjmuje opcje połączenia z bazą danych (np. ścieżkę do pliku SQLite)
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet oznacza tabelę w bazie danych mapowaną przez ORM na podstawie klasy modelu
        public DbSet<ExerciseType> ExerciseTypes { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }
        public DbSet<PerformedExercise> PerformedExercises { get; set; }
    }
}
