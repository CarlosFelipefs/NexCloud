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
    public interface IGameServerService
    {
        Task<GameServerDto> addAsync(GameServerDto dto);

        Task removeAsync(Guid id);

        Task<GameServerDto?> getAsync(Guid id);

        Task<IEnumerable<GameServerDto>>
            getAllAsync(Expression<Func<GameServer, bool>> expression);

        Task updateAsync(GameServerDto dto);

        Task<IEnumerable<GameServerDto>> getByUserAsync(Guid userId);
    }
}
