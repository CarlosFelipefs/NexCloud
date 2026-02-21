using NexCloud.Dominio.Payments;
using NexCloud.Dominio.Support;

namespace NexCloud.Dominio.Entidades
{
    /// <summary>
    /// Representa um cliente ou administrador da plataforma.
    /// É a entidade principal do sistema.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Identificador único do usuário (Chave Primária).
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Nome completo do usuário.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Email usado para login e comunicação.
        /// Deve ser único no banco.
        /// </summary>
        public string Email { get; private set; } = string.Empty;

        /// <summary>
        /// Senha criptografada (nunca armazenar senha em texto puro).
        /// </summary>
        public string PasswordHash { get; private set; } = string.Empty;

        /// <summary>
        /// Telefone para contato.
        /// </summary>
        public string Phone { get; private set; } = string.Empty;

        /// <summary>
        /// CPF ou CNPJ para fins de cobrança.
        /// </summary>
        public string Document { get; private set; } = string.Empty;

        /// <summary>
        /// Indica se o usuário está ativo ou bloqueado.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Data de criação da conta.
        /// </summary>
        public DateTime CreatedAt { get; private set; }

        // ==========================
        // Relacionamentos
        // ==========================

        public ICollection<Service> Services { get; set; } = new List<Service>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<HostingAccount> hostingAccounts { get; set; } = new List<HostingAccount>();
        public ICollection<GameServer> gameServers { get; set; } = new List<GameServer>();
    }
}
