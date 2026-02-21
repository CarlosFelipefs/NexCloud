using NexCloud.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface IPlanRepositorio
    {
        Task<Plan> addAsync(Plan plans);
        Task removeAsyc(Plan plans);
        Task<Plan?> getAsyc(int id);
        Task<IEnumerable<Plan>>
            getAllAsync(Expression<Func<Plan, bool>>
                        expression);
        Task updateAsync(Plan plans);
    }
}
