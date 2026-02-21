namespace NexCloud.Dominio.Support
{
    /// Representa cada mensagem enviada dentro de um ticket.
    /// Permite conversa entre cliente e administrador.
    public class TicketMessage
    {
        /// <summary>
        /// Identificador da mensagem.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Ticket ao qual a mensagem pertence.
        /// </summary>
        public Guid TicketId { get; private set; }

        /// <summary>
        /// Usuário que enviou a mensagem.
        /// </summary>
        public Guid SenderId { get; private set; }

        /// <summary>
        /// Conteúdo da mensagem.
        /// </summary>
        public string Message { get; private set; } = string.Empty;

        /// <summary>
        /// Data e hora de envio.
        /// </summary>
        public DateTime SentAt { get; private set; }

        public Ticket Ticket { get; set; }
    }
}
