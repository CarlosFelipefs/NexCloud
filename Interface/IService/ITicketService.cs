using Dominio.Dto;
using NexCloud.Dominio.Support;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.IService
{
    public interface ITicketService
    {
        Task<TicketDto> addAsync(TicketDto dto);

        Task removeAsync(Guid id);

        Task<TicketDto?> getAsync(Guid id);

        Task<IEnumerable<TicketDto>>
            getAllAsync(Expression<Func<Ticket, bool>> expression);

        Task updateAsync(TicketDto dto);

        Task<IEnumerable<TicketDto>> getByUserAsync(Guid userId);
    }
}
