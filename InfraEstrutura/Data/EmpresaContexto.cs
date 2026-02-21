using Microsoft.EntityFrameworkCore;
using NexCloud.Dominio.Entidades;
using NexCloud.Dominio.Payments;
using NexCloud.Dominio.Support;

namespace NexCloud.InfraEstrutura.Data
{
    public class EmpresaContexto : DbContext
    {
        public EmpresaContexto(DbContextOptions<EmpresaContexto> opcoes) : base(opcoes)
        {
        }

        public DbSet<Plan> planos { get; set; }
        public DbSet<Service> servicos { get; set; }
        public DbSet<HostingAccount> contasHospedagem { get; set; }
        public DbSet<GameServer> servidoresJogo { get; set; }
        public DbSet<Payment> pagamentos { get; set; }
        public DbSet<User> usuarios { get; set; }
        public DbSet<Ticket> tickets { get; set; }
        public DbSet<TicketMessage> mensagensTicket { get; set; }
        public DbSet<ServerNode> serverNodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // 📦 PLAN
            // ==========================================
            modelBuilder.Entity<Plan>(builder =>
            {
                builder.HasKey(p => p.Id);

                builder.Property(p => p.Name)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(p => p.Price)
                       .HasPrecision(10, 2)
                       .IsRequired();

                builder.Property(p => p.Storage)
                       .IsRequired();
            });

            // ==========================================
            // 🛠 SERVICE (N:1 com User)
            // ==========================================
            modelBuilder.Entity<Service>(builder =>
            {
                builder.HasKey(s => s.Id);

                builder.Property(s => s.Name)
                       .IsRequired()
                       .HasMaxLength(150);

                builder.HasOne(s => s.User)
                       .WithMany(u => u.Services)
                       .HasForeignKey(s => s.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // ==========================================
            // 🌐 HOSTING ACCOUNT
            // ==========================================
            modelBuilder.Entity<HostingAccount>(builder =>
            {
                builder.HasKey(h => h.Id);

                builder.Property(h => h.Domain)
                       .IsRequired()
                       .HasMaxLength(150);

                // FK -> User
                builder.HasOne(h => h.Users)
                       .WithMany(u => u.hostingAccounts)
                       .HasForeignKey(h => h.UserId)
                       .OnDelete(DeleteBehavior.Cascade);

                // FK -> Plan
                builder.HasOne(h => h.Plans)
                       .WithMany(p => p.hostingAccounts)
                       .HasForeignKey(h => h.PlanId)
                       .OnDelete(DeleteBehavior.Restrict);

                // FK -> ServerNode
                builder.HasOne(h => h.ServerNode)
                       .WithMany(s => s.HostingAccounts)
                       .HasForeignKey(h => h.ServerNodeId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // ==========================================
            // 🎮 GAME SERVER
            // ==========================================
            modelBuilder.Entity<GameServer>(builder =>
            {
                builder.HasKey(g => g.Id);

                builder.Property(g => g.GameType)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(g => g.IP)
                       .IsRequired()
                       .HasMaxLength(50);

                // FK -> User
                builder.HasOne(g => g.Users)
                       .WithMany(u => u.gameServers)
                       .HasForeignKey(g => g.UserID)
                       .OnDelete(DeleteBehavior.Cascade);

                // FK -> ServerNode
                builder.HasOne(g => g.ServerNode)
                       .WithMany(s => s.GameServers)
                       .HasForeignKey(g => g.ServerNodeId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // ==========================================
            // 💳 PAYMENT
            // ==========================================
            modelBuilder.Entity<Payment>(builder =>
            {
                builder.HasKey(p => p.Id);

                builder.Property(p => p.Amount)
                       .HasPrecision(10, 2)
                       .IsRequired();

                builder.Property(p => p.Status)
                       .IsRequired();

                builder.Property(p => p.Method)
                       .IsRequired();

                // FK -> User
                builder.HasOne(p => p.User)
                       .WithMany(u => u.Payments)
                       .HasForeignKey(p => p.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // ==========================================
            // 👤 USER
            // ==========================================
            modelBuilder.Entity<User>(builder =>
            {
                builder.HasKey(u => u.Id);

                builder.Property(u => u.Name)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(u => u.PasswordHash)
                       .IsRequired();

                builder.HasIndex(u => u.Name)
                       .IsUnique();
            });

            // ==========================================
            // 🎫 TICKET
            // ==========================================
            modelBuilder.Entity<Ticket>(builder =>
            {
                builder.HasKey(t => t.Id);

                builder.Property(t => t.Subject)
                       .IsRequired()
                       .HasMaxLength(150);

                builder.Property(t => t.Status)
                       .IsRequired();

                builder.HasOne(t => t.User)
                       .WithMany(u => u.Tickets)
                       .HasForeignKey(t => t.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // ==========================================
            // 💬 TICKET MESSAGE
            // ==========================================
            modelBuilder.Entity<TicketMessage>(builder =>
            {
                builder.HasKey(m => m.Id);

                builder.Property(m => m.Message)
                       .IsRequired();

                builder.HasOne(m => m.Ticket)
                       .WithMany(t => t.Messages)
                       .HasForeignKey(m => m.TicketId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // ==========================================
            // 🖥 SERVER NODE
            // ==========================================
            modelBuilder.Entity<ServerNode>(builder =>
            {
                builder.HasKey(s => s.Id);

                builder.Property(s => s.IPAddress)
                       .IsRequired()
                       .HasMaxLength(50);

                builder.Property(s => s.Status)
                       .IsRequired();
            });
        }
    }
}