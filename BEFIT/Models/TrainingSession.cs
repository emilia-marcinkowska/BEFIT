using System.ComponentModel.DataAnnotations;

namespace BEFIT.Models
{
    // czas trwania treningu
    public class TrainingSession
    {
        public int Id { get; set; }

        // Data i godzina rozpoczęcia treningu
        [Required(ErrorMessage = "Data i czas rozpoczęcia są wymagane.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Początek sesji", Description = "Wybierz datę i godzinę rozpoczęcia treningu.")]
        public DateTime StartTime { get; set; }

        // Data i godzina zakończenia treningu
        [Required(ErrorMessage = "Data i czas zakończenia są wymagane.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Koniec sesji", Description = "Wybierz datę i godzinę zakończenia treningu.")]
        public DateTime EndTime { get; set; }

        public string UserId { get; set; } = string.Empty;
    }
}
