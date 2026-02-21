using NexCloud.Dominio.Enums;

namespace NexCloud.Dominio.Entidades
{
    /// Representa um servidor físico (PC) da infraestrutura.
    public class ServerNode
    {
        public Guid Id { get; private set; }

        /// <summary>
        /// Nome interno do node (Node-01).
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// IP do servidor físico.
        /// </summary>
        public string IPAddress { get; private set; } = string.Empty;

        public decimal CpuUsage { get; private set; }
        public decimal RamUsage { get; private set; }
        public decimal DiskUsage { get; private set; }

        public NodeStatus Status { get; private set; }

        public ICollection<HostingAccount> HostingAccounts { get; set; } = new List<HostingAccount>();
        public ICollection<GameServer> GameServers { get; set; } = new List<GameServer>();
    }
}
