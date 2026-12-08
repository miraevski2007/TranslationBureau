namespace AnimalShelter.Data.Models
{
    // Сущность "Ветеринарное мероприятие" (сторона "многие")
    public class VeterinaryEvent
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public decimal Cost { get; set; }

        // Внешний ключ на Animal
        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }
    }
}
