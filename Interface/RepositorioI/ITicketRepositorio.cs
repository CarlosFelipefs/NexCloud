using NexCloud.Dominio.Support;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface ITicketRepositorio
    {
        Task<Ticket> addAsync(Ticket ticket);
        Task removeAsyc(Ticket ticket);
        Task<Ticket?> getAsyc(int id);
        Task<IEnumerable<Ticket>>
            getAllAsync(Expression<Func<Ticket, bool>>
                        expression);
        Task updateAsync(Ticket ticket);
    }
}
