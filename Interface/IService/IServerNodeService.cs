using Dominio.Dto;
using NexCloud.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.IService
{
    public interface IServerNodeService
    {
        Task<ServerNodeDto> addAsync(ServerNodeDto dto);

        Task removeAsync(Guid id);

        Task<ServerNodeDto?> getAsync(Guid id);

        Task<IEnumerable<ServerNodeDto>>
            getAllAsync(Expression<Func<ServerNode, bool>> expression);

        Task updateAsync(ServerNodeDto dto);
    }
}
