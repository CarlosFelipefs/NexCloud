using NexCloud.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Interface.RepositorioI
{
    public interface IHostingAccountRepositorio
    {
        Task<HostingAccount> addAsync(HostingAccount hostingAccount);
        Task removeAsyc(HostingAccount hostingAccount);
        Task<HostingAccount?> getAsyc(int id);
        Task<IEnumerable<HostingAccount>>
            getAllAsync(Expression<Func<HostingAccount, bool>>
                        expression);
        Task updateAsync(HostingAccount hostingAccount);
    }
}
