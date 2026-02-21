using NexCloud.Dominio.Support;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface ITicketMessageRepositorio
    {
        Task<TicketMessage> addAsync(TicketMessage ticketMessage);
        Task removeAsyc(TicketMessage ticketMessage);
        Task<TicketMessage?> getAsyc(int id);
        Task<IEnumerable<TicketMessage>>
            getAllAsync(Expression<Func<TicketMessage, bool>>
                        expression);
        Task updateAsync(TicketMessage ticketMessage);
    }
}
