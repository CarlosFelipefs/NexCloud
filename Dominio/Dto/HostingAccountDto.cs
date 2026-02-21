using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Dto
{
    public class HostingAccountDto
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int ServerNodeId { get; set; }
        public int UserId { get; set; }
        public int PlanId { get; set; }
        public string Domain { get; set; } = string.Empty;
        public bool SSLActive { get; set; }
        public decimal DiskUsage { get; set; }
    }
}
