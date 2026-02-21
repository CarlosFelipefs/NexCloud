namespace NexCloud.Dominio.Entidades
{
    /// Representa uma conta de hospedagem web criada manualmente
    /// após aprovação do pagamento.
    public class HostingAccount
    {
        public Guid Id { get; private set; }

        /// <summary>
        /// Serviço contratado vinculado.
        /// </summary>
        public Guid ServiceId { get; private set; }

        /// <summary>
        /// Node físico onde a hospedagem está alocada.
        /// </summary>
        public Guid ServerNodeId { get; private set; }

        public Guid UserId { get; private set; }

        public Guid PlanId { get; private set; }

        /// <summary>
        /// Domínio principal do cliente.
        /// </summary>
        public string Domain { get; private set; } = string.Empty;

        /// <summary>
        /// Indica se o SSL está ativo.
        /// </summary>
        public bool SSLActive { get; private set; }

        /// <summary>
        /// Espaço em disco utilizado atualmente.
        /// </summary>
        public decimal DiskUsage { get; private set; }

        // Navegação
        public User Users { get; set; }
        public Service Service { get; set; }
        public ServerNode ServerNode { get; set; }
        
        public Plan Plans { get; set; }
    }
}
