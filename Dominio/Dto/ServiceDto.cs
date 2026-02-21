using NexCloud.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Dto
{
    public class ServiceDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PlanId { get; set; }
        public int? GameServerId { get; set; }
        public int? HostingAccountId { get; set; }
        public ServiceStatus Status { get; private set; }

        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }
        public DateTime ExpirationDate { get; private set; }
    }
}
