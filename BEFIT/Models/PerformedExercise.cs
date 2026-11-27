using System.ComponentModel.DataAnnotations;

namespace BEFIT.Models
{
    // zapisuje konkretne wykonanie ćwiczenia w sesji
    public class PerformedExercise
    {
        public int Id { get; set; }

        // Wybór sesji treningowej
        [Required(ErrorMessage = "Wybór sesji treningowej jest wymagany.")]
        [Display(Name = "Sesja treningowa", Description = "Wybierz swoją sesję treningową.")]
        public int TrainingSessionId { get; set; }

        // Pozwala pobrać sesję treningową
        public TrainingSession? TrainingSession { get; set; }

        // Klucz obcy wskazujący na wybrany typ ćwiczenia
        [Required(ErrorMessage = "Wybór typu ćwiczenia jest wymagany.")]
        [Display(Name = "Typ ćwiczenia", Description = "Wybierz ćwiczenie z listy.")]
        public int ExerciseTypeId { get; set; }

        // Pozwala pobrać typ ćwiczenia
        public ExerciseType? ExerciseType { get; set; }

        // Obciążenie w kilogramach
        [Required(ErrorMessage = "Obciążenie jest wymagane.")]
        [Range(0, 1000, ErrorMessage = "Obciążenie musi mieścić się w zakresie od 0 do 1000 kg.")]
        [Display(Name = "Obciążenie (kg)", Description = "Podaj użyte obciążenie w kilogramach (0 dla ćwiczeń bez ciężaru).")]
        public double Weight { get; set; }

        // Liczba serii
        [Required(ErrorMessage = "Liczba serii jest wymagana.")]
        [Range(1, 100, ErrorMessage = "Liczba serii musi wynosić od 1 do 100.")]
        [Display(Name = "Liczba serii", Description = "Podaj liczbę wykonanych serii.")]
        public int Sets { get; set; }

        // Liczba powtórzeń w pojedynczej serii 
        [Required(ErrorMessage = "Liczba powtórzeń jest wymagana.")]
        [Range(1, 500, ErrorMessage = "Liczba powtórzeń w serii musi wynosić od 1 do 500.")]
        [Display(Name = "Liczba powtórzeń", Description = "Podaj liczbę powtórzeń w jednej serii.")]
        public int Reps { get; set; }

        public string UserId { get; set; } = string.Empty;
    }
}
