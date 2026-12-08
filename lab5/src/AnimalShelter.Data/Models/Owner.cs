using System.ComponentModel.DataAnnotations.Schema;
namespace AnimalShelter.Data.Models
{
    [Table("owners")]
    public class Owner
    {
        [Column("id")] public int Id { get; set; }
        [Column("full_name")] public string FullName { get; set; } = string.Empty;
        [Column("address")] public string? Address { get; set; }
        [Column("phone")] public string? Phone { get; set; }
    }
}
