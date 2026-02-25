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
    public interface ITicketMessageService
    {
        Task<TicketMessageDto> addAsync(TicketMessageDto dto);

        Task removeAsync(Guid id);

        Task<TicketMessageDto?> getAsync(Guid id);

        Task<IEnumerable<TicketMessageDto>>
            getAllAsync(Expression<Func<TicketMessage, bool>> expression);

        Task updateAsync(TicketMessageDto dto);

        Task<IEnumerable<TicketMessageDto>> getByTicketAsync(Guid ticketId);
    }
}
