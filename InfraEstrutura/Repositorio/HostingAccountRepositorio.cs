using NexCloud.Dominio.Entidades;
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
    public class HostingAccountRepositorio
    {
        private EmpresaContexto contexto;

        public HostingAccountRepositorio(EmpresaContexto contexto) {
            this.contexto = contexto;

        }

        public async Task<HostingAccount> addAsync(HostingAccount hostingAccount)
        {
            await contexto.contasHospedagem.AddAsync(hostingAccount);
            await contexto.SaveChangesAsync();
            return hostingAccount;
        }

        public async Task<IEnumerable<HostingAccount>> getAllAsync(Expression<Func<HostingAccount, bool>> expression)
        {
            return await contexto.contasHospedagem
                .Where(expression)
                .OrderBy(p => p.Domain)
                .ToListAsync();
        }

        public async Task<HostingAccount?> getAsync(Guid id)
        {
            return await contexto.contasHospedagem
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task removeAsync(HostingAccount hostingAccount)
        {
            contexto.contasHospedagem.Remove(hostingAccount);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(HostingAccount hostingAccount)
        {
            var local = contexto.Set<HostingAccount>()
                .Local
                .FirstOrDefault(entry => entry.Id == hostingAccount.Id);

            if (local != null)
            {
                contexto.Entry(local).State = EntityState.Detached;
            }

            contexto.Entry(hostingAccount).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
