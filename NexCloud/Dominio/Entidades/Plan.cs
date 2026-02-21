using NexCloud.Dominio.Enums;

namespace NexCloud.Dominio.Entidades
{
    /// <summary>
    /// Define um plano comercial que pode ser contratado.
    /// </summary>
    public class Plan
    {
        public Guid Id { get; private set; }

        /// <summary>
        /// Nome do plano (Start, Pro, Gamer 8GB).
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// Tipo do plano: Hosting ou GameServer.
        /// </summary>
        public PlanType Type { get; private set; }

        /// <summary>
        /// Valor mensal do plano.
        /// </summary>
        public decimal Price { get; private set; }

        /// <summary>
        /// Recursos alocados.
        /// </summary>
        public int Cpu { get; private set; }
        public int Ram { get; private set; }
        public int Storage { get; private set; }
        public int Bandwidth { get; private set; }

        /// <summary>
        /// Número máximo de jogadores (somente para jogos).
        /// </summary>
        public int? MaxPlayers { get; private set; }

        /// <summary>
        /// Define se o plano está disponível para venda.
        /// </summary>
        public bool IsActive { get; private set; }

        public ICollection<HostingAccount> hostingAccounts { get; set; } = new List<HostingAccount>();
    }
}
