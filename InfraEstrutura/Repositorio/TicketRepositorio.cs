using NexCloud.Dominio.Support;
using NexCloud.InfraEstrutura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InfraEstrutura.Repositorio
{
    public class TicketRepositorio
    {
        private EmpresaContexto contexto;

        public TicketRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<Ticket> addAsync(Ticket ticket)
        {
            await contexto.tickets.AddAsync(ticket);
            await contexto.SaveChangesAsync();
            return ticket;
        }

        public async Task<IEnumerable<Ticket>> getAllAsync(Expression<Func<Ticket, bool>> expression)
        {
            return await contexto.tickets
                .Where(expression)
                .Include(t => t.User)
                .ToListAsync();
        }

        public async Task<Ticket?> getAsync(Guid id)
        {
            return await contexto.tickets
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task removeAsync(Ticket ticket)
        {
            contexto.tickets.Remove(ticket);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(Ticket ticket)
        {
            var local = contexto.Set<Ticket>()
                .Local
                .FirstOrDefault(entry => entry.Id == ticket.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(ticket).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
