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
    public interface IPlanService
    {
        Task<PlanDto> addAsync(PlanDto planDto);

        Task removeAsync(Guid id);

        Task<PlanDto?> getAsync(Guid id);

        Task<IEnumerable<PlanDto>>
            getAllAsync(Expression<Func<Plan, bool>> expression);

        Task updateAsync(PlanDto planDto);
    }
}
