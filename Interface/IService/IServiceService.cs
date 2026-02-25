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
    public interface IServiceService
    {
        Task<ServiceDto> addAsync(ServiceDto serviceDto);

        Task removeAsync(Guid id);

        Task<ServiceDto?> getAsync(Guid id);

        Task<IEnumerable<ServiceDto>>
            getAllAsync(Expression<Func<Service, bool>> expression);

        Task updateAsync(ServiceDto serviceDto);

        Task<IEnumerable<ServiceDto>> getByUserAsync(Guid userId);
    }
}
