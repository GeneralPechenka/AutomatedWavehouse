using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class ReceiptDocumentEditDto
    {
        public Guid Id { get; set; }
        public string Number { get; set; }
        public DateOnly Date { get; set; }
        public List<ReceiptResourceEditDto> Resources { get; set; } = new();
    }
}
