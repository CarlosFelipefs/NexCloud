using NexCloud.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface IServerNodeRepositorio
    {
        Task<ServerNode> addAsync(ServerNode serverNode);
        Task removeAsyc(ServerNode serverNode);
        Task<ServerNode?> getAsyc(int id);
        Task<IEnumerable<ServerNode>>
            getAllAsync(Expression<Func<ServerNode, bool>>
                        expression);
        Task updateAsync(ServerNode serverNode);
    }
}
