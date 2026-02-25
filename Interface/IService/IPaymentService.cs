using Dominio.Dto;
using NexCloud.Dominio.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.IService
{
    public interface IPaymentService
    {
        Task<PaymentDto> addAsync(PaymentDto dto);

        Task removeAsync(Guid id);

        Task<PaymentDto?> getAsync(Guid id);

        Task<IEnumerable<PaymentDto>>
            getAllAsync(Expression<Func<Payment, bool>> expression);

        Task updateAsync(PaymentDto dto);

        Task<IEnumerable<PaymentDto>> getByUserAsync(Guid userId);
    }
}
