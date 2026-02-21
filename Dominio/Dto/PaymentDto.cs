using NexCloud.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Dto
{
    public class PaymentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ServiceId { get; set; }
        public PaymentStatus Status { get;  set; }
        public PaymentMethod Method { get;  set; }

        public DateTime DueDate { get;  set; }
        public DateTime? PaidAt { get;  set; }
        public decimal Amount { get; set; }

    }
}
