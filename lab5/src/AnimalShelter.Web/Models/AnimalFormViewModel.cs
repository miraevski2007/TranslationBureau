using System.ComponentModel.DataAnnotations;
namespace AnimalShelter.Web.Models
{
    public class AnimalFormViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Введите кличку")]
        [StringLength(50)]
        public string Nickname { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введите вид")]
        public string Species { get; set; } = string.Empty;
        public string? Breed { get; set; }
        public string? Gender { get; set; }
        [Range(0, 100)]
        public decimal? AgeYears { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public string Status { get; set; } = "Доступен";
    }
}
