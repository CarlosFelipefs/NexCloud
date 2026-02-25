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
    public class ServerNodeRepositorio
    {
        private EmpresaContexto contexto;

        public ServerNodeRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<ServerNode> addAsync(ServerNode node)
        {
            await contexto.serverNodes.AddAsync(node);
            await contexto.SaveChangesAsync();
            return node;
        }

        public async Task<IEnumerable<ServerNode>> getAllAsync(Expression<Func<ServerNode, bool>> expression)
        {
            return await contexto.serverNodes
                .Where(expression)
                .ToListAsync();
        }

        public async Task<ServerNode?> getAsync(Guid id)
        {
            return await contexto.serverNodes
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task removeAsync(ServerNode node)
        {
            contexto.serverNodes.Remove(node);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(ServerNode node)
        {
            var local = contexto.Set<ServerNode>()
                .Local
                .FirstOrDefault(entry => entry.Id == node.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(node).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
