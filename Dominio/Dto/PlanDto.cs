using NexCloud.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Dto
{
    public class PlanDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Storage { get; set; }
        public int Cpu { get; private set; }
        public int Ram { get; private set; }
        public int Bandwidth { get; private set; }
        public int? MaxPlayers { get; private set; }
        public bool IsActive { get; private set; }
        public PlanType Type { get; private set; }

        // Quantidade de contas usando esse plano (opcional)
        public int TotalAccounts { get; set; }
    }
}
