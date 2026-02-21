using NexCloud.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface IServiceRepositorio
    {
        Task<Service> addAsync(Service service);
        Task removeAsyc(Service service);
        Task<Service?> getAsyc(int id);
        Task<IEnumerable<Service>>
            getAllAsync(Expression<Func<Service, bool>>
                        expression);
        Task updateAsync(Service service);
    }
}
