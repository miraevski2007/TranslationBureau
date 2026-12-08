using System.ComponentModel.DataAnnotations.Schema;
namespace AnimalShelter.Data.Models
{
    [Table("adoption_requests")]
    public class AdoptionRequest
    {
        [Column("id")] public int Id { get; set; }
        [Column("animal_id")] public int AnimalId { get; set; }
        public virtual Animal? Animal { get; set; }
        [Column("owner_id")] public int OwnerId { get; set; }
        public virtual Owner? Owner { get; set; }
        [Column("request_date")] public DateTime RequestDate { get; set; } = DateTime.Today;
        [Column("status")] public string Status { get; set; } = "Ожидание";
        [Column("interview_result")] public string? InterviewResult { get; set; }
    }
}
