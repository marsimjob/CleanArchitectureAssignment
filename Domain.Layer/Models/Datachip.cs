using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Layer.Models
{
    public class Datachip
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal StorageCapacity { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool isActive { get; set; } 
    }
}
