using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Layer.DatachipCRUDs.Commands
{
    public class DatachipUpdateByIdCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public string Name { get; set; }    = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal StorageAmount { get; set; }
        public string StorageUnit { get; set; } = string.Empty;
            public int DataComponentId { get; set; }
    }
}
