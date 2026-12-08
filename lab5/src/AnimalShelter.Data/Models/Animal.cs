using System.ComponentModel.DataAnnotations.Schema;
namespace AnimalShelter.Data.Models
{
    [Table("animals")]
    public class Animal
    {
        [Column("id")] public int Id { get; set; }
        [Column("nickname")] public string Nickname { get; set; } = string.Empty;
        [Column("species")] public string Species { get; set; } = string.Empty;
        [Column("breed")] public string? Breed { get; set; }
        [Column("gender")] public string? Gender { get; set; }
        [Column("age_years")] public decimal? AgeYears { get; set; }
        [Column("arrival_date")] public DateTime? ArrivalDate { get; set; }
        [Column("status")] public string Status { get; set; } = "Доступен";
    }
}
