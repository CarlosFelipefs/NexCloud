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
    public class ServiceRepositorio
    {
        private EmpresaContexto contexto;

        public ServiceRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<Service> addAsync(Service service)
        {
            await contexto.servicos.AddAsync(service);
            await contexto.SaveChangesAsync();
            return service;
        }

        public async Task<IEnumerable<Service>> getAllAsync(Expression<Func<Service, bool>> expression)
        {
            return await contexto.servicos
                .Where(expression)
                .Include(s => s.User)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Service?> getAsync(Guid id)
        {
            return await contexto.servicos
                .Include(s => s.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task removeAsync(Service service)
        {
            contexto.servicos.Remove(service);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(Service service)
        {
            var local = contexto.Set<Service>()
                .Local
                .FirstOrDefault(entry => entry.Id == service.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(service).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
