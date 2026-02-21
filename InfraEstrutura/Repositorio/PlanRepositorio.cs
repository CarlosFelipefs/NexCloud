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
    public class PlanRepositorio
    {
        private  EmpresaContexto contexto;

        public PlanRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<Plan> addAsync(Plan plan)
        {
            await contexto.planos.AddAsync(plan);
            await contexto.SaveChangesAsync();
            return plan;
        }

        public async Task<IEnumerable<Plan>> getAllAsync(Expression<Func<Plan, bool>> expression)
        {
            return await contexto.planos
                .Where(expression)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Plan?> getAsync(Guid id)
        {
            return await contexto.planos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task removeAsync(Plan plan)
        {
            contexto.planos.Remove(plan);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(Plan plan)
        {
            var local = contexto.Set<Plan>()
                .Local
                .FirstOrDefault(entry => entry.Id == plan.Id);

            if (local != null)
            {
                contexto.Entry(local).State = EntityState.Detached;
            }

            contexto.Entry(plan).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
