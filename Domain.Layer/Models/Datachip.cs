using Domain.Layer.ValueObjects;

namespace Domain.Layer.Models
{
    public class Datachip
    {
        public int Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public StorageCapacity StorageCapacity { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        // Foreign key to DataComponent
        public int DataComponentId { get; set; }
        public DataComponent DataComponent { get; set; }
    }
}
