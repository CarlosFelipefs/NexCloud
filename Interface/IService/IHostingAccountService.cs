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
    public interface IHostingAccountService
    {
        Task<HostingAccountDto> addAsync(HostingAccountDto dto);

        Task removeAsync(Guid id);

        Task<HostingAccountDto?> getAsync(Guid id);

        Task<IEnumerable<HostingAccountDto>>
            getAllAsync(Expression<Func<HostingAccount, bool>> expression);

        Task updateAsync(HostingAccountDto dto);

        Task<IEnumerable<HostingAccountDto>> getByUserAsync(Guid userId);
    }
}
