using NexCloud.Dominio.Enums;

namespace NexCloud.Dominio.Entidades
{
    /// Representa um servidor de jogo provisionado manualmente
    /// por um administrador após a contratação.
    public class GameServer
    {
        /// <summary>
        /// Identificador único do servidor.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// Serviço contratado ao qual este servidor pertence.
        /// </summary>
        public Guid ServiceId { get; private set; }

        /// <summary>
        /// Node físico onde o servidor está hospedado.
        /// </summary>
        public Guid ServerNodeId { get; private set; }

        public Guid UserID { get; private set; }

        /// <summary>
        /// Tipo de jogo (Minecraft, FiveM, CS2...).
        /// </summary>
        public string GameType { get; private set; } = string.Empty;

        /// <summary>
        /// IP público usado para conexão.
        /// </summary>
        public string IP { get; private set; } = string.Empty;

        /// <summary>
        /// Porta utilizada pelo servidor.
        /// </summary>
        public int Port { get; private set; }

        /// <summary>
        /// Status atual do servidor.
        /// </summary>
        public ServerStatus Status { get; private set; }

        // Navegação
        public User Users { get; set; }
        public Service Service { get; set; }
        public ServerNode ServerNode { get; set; }
    }
}
