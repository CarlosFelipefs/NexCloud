using NexCloud.Dominio.Payments;
using NexCloud.InfraEstrutura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace InfraEstrutura.Repositorio
{
    public class PaymentRepositorio
    {
        private EmpresaContexto contexto;

        public PaymentRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<Payment> addAsync(Payment payment)
        {
            await contexto.pagamentos.AddAsync(payment);
            await contexto.SaveChangesAsync();
            return payment;
        }

        public async Task<IEnumerable<Payment>> getAllAsync(Expression<Func<Payment, bool>> expression)
        {
            return await contexto.pagamentos
                .Where(expression)
                .Include(p => p.User)
                .ToListAsync();
        }

        public async Task<Payment?> getAsync(Guid id)
        {
            return await contexto.pagamentos
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task removeAsync(Payment payment)
        {
            contexto.pagamentos.Remove(payment);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(Payment payment)
        {
            var local = contexto.Set<Payment>()
                .Local
                .FirstOrDefault(entry => entry.Id == payment.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(payment).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
