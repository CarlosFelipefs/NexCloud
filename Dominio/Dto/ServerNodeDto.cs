using NexCloud.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Dto
{
    public class ServerNodeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IpAddress { get; set; }
        public decimal CpuUsage { get; private set; }
        public decimal RamUsage { get; private set; }
        public decimal DiskUsage { get; private set; }

        public NodeStatus Status { get; private set; }
    }
}
