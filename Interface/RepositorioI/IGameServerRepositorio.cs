using NexCloud.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface IGameServerRepositorio
    {
        Task<GameServer> addAsync(GameServer gameServer);
        Task removeAsyc(GameServer gameServer);
        Task<GameServer?> getAsyc(int id);
        Task<IEnumerable<GameServer>>
            getAllAsync(Expression<Func<GameServer, bool>>
                        expression);
        Task updateAsync(GameServer gameServer);
    }
}
