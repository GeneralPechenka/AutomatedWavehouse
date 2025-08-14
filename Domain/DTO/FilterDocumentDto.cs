using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class FilterDocumentDto
    {
        public List<Guid>? documents { get; set; }
        public List<Guid>? resources { get; set; } 
        public List<Guid>? measureUnits { get; set; }
        public DateOnly? start { get; set; }
        public DateOnly? end { get; set; }
    }
}
