using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DTOs
{
    public class DatachipDto 
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal StorageAmount { get; set; }
        public string StorageUnit { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
