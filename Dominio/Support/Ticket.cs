using NexCloud.Dominio.Entidades;
using NexCloud.Dominio.Enums;

namespace NexCloud.Dominio.Support
{
    /// <summary>
    /// Representa um chamado de suporte.
    /// </summary>
    public class Ticket
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        /// <summary>
        /// Assunto do problema.
        /// </summary>
        public string Subject { get; private set; } = string.Empty;

        public TicketStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public User User { get; set; }
        public ICollection<TicketMessage> Messages { get; set; }
    }
}
