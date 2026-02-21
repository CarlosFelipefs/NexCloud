using NexCloud.Dominio.Enums;

namespace NexCloud.Dominio.Entidades
{
    /// <summary>
    /// Representa um serviço contratado por um usuário.
    /// </summary>
    public class Service
    {
        public Guid Id { get; private set; }

        /// <summary>
        /// Cliente que contratou.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Plano escolhido.
        /// </summary>
        public Guid PlanId { get; private set; }
        public Guid? GameServerId { get; private set; }
        public Guid? HostingAccountId { get; private set; }

        /// <summary>
        /// Status do serviço (Active, Suspended...).
        /// </summary>
        public ServiceStatus Status { get; private set; }

        public string Name { get;set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }
        public DateTime ExpirationDate { get; private set; }

        // Navegação
        public User User { get; set; }
        public Plan Plan { get; set; }

        public GameServer GameServer { get; set; }
        public HostingAccount HostingAccount { get; set; }
    }
}
