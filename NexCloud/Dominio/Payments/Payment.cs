using NexCloud.Dominio.Entidades;
using NexCloud.Dominio.Enums;

namespace NexCloud.Dominio.Payments
{
    /// <summary>
    /// Representa uma cobrança vinculada a um serviço.
    /// </summary>
    public class Payment
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }
        public Guid ServiceId { get; private set; }

        /// <summary>
        /// Valor da cobrança.
        /// </summary>
        public decimal Amount { get; private set; }

        /// <summary>
        /// Situação do pagamento.
        /// </summary>
        public PaymentStatus Status { get; private set; }
        public PaymentMethod Method { get; private set; }

        public DateTime DueDate { get; private set; }
        public DateTime? PaidAt { get; private set; }

        public User User { get; set; }
        public Service Service { get; set; }
    }
}
