using NexCloud.Dominio.Payments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface IPaymentRepositorio
    {
        Task<Payment> addAsync(Payment payment);
        Task removeAsyc(Payment payment);
        Task<Payment?> getAsyc(int id);
        Task<IEnumerable<Payment>>
            getAllAsync(Expression<Func<Payment, bool>>
                        expression);
        Task updateAsync(Payment payment);
    }
}
