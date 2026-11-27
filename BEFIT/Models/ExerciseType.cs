using System.ComponentModel.DataAnnotations; 

namespace BEFIT.Models 
{
    // Model przechowuje typy ćwiczeń (np. przysiad,), każdy widzi, a zarządza administrator
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa ćwiczenia musi mieć od 2 do 100 znaków.")]
        [Display(Name = "Nazwa ćwiczenia", Description = "Podaj czytelny opis lub nazwę typu ćwiczenia.")] 
        public string Name { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Opis nie może przekraczać 300 znaków.")]
        [Display(Name = "Opis ćwiczenia", Description = "Opcjonalna krótka informacja o technice lub partii mięśniowej.")]
        public string? Description { get; set; }
    }
}
