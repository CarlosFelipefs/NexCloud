using NexCloud.Dominio.Entidades;

namespace NexCloud.Dominio.Auth
{
    /// <summary>
    /// Token usado para renovar autenticação JWT.
    /// </summary>
    public class RefreshToken
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        /// <summary>
        /// Token seguro gerado pelo sistema.
        /// </summary>
        public string Token { get; private set; } = string.Empty;

        /// <summary>
        /// Data de expiração do token.
        /// </summary>
        public DateTime ExpiresAt { get; private set; }

        /// <summary>
        /// Indica se o token foi revogado.
        /// </summary>
        public bool IsRevoked { get; private set; }

        public User User { get; set; }
    }
}
