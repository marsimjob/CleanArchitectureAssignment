namespace Domain.Layer.Models
{
    public class DataComponent
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        // One DataComponent has many Datachips
        public List<Datachip> Datachips { get; set; } = new();
    }
}
