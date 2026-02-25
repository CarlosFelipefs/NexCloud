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
    public class TicketMessageRepositorio
    {
        private EmpresaContexto contexto;

        public TicketMessageRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<TicketMessage> addAsync(TicketMessage message)
        {
            await contexto.mensagensTicket.AddAsync(message);
            await contexto.SaveChangesAsync();
            return message;
        }

        public async Task<IEnumerable<TicketMessage>> getAllAsync(Expression<Func<TicketMessage, bool>> expression)
        {
            return await contexto.mensagensTicket
                .Where(expression)
                .Include(m => m.Ticket)
                .ToListAsync();
        }

        public async Task<TicketMessage?> getAsync(Guid id)
        {
            return await contexto.mensagensTicket
                .Include(m => m.Ticket)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task removeAsync(TicketMessage message)
        {
            contexto.mensagensTicket.Remove(message);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(TicketMessage message)
        {
            var local = contexto.Set<TicketMessage>()
                .Local
                .FirstOrDefault(entry => entry.Id == message.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(message).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
