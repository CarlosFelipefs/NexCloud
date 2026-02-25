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
    public interface IUserService
    {
        Task<UserDto> addAsync(UserDto dto);

        Task removeAsync(Guid id);

        Task<UserDto?> getAsync(Guid id);

        Task<IEnumerable<UserDto>>
            getAllAsync(Expression<Func<User, bool>> expression);

        Task updateAsync(UserDto dto);
    }
}
