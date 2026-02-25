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
    public class GameServerRepositorio
    {
        private EmpresaContexto contexto;

        public GameServerRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<GameServer> addAsync(GameServer server)
        {
            await contexto.servidoresJogo.AddAsync(server);
            await contexto.SaveChangesAsync();
            return server;
        }

        public async Task<IEnumerable<GameServer>> getAllAsync(Expression<Func<GameServer, bool>> expression)
        {
            return await contexto.servidoresJogo
                .Where(expression)
                .Include(g => g.Users)
                .Include(g => g.ServerNode)
                .ToListAsync();
        }

        public async Task<GameServer?> getAsync(Guid id)
        {
            return await contexto.servidoresJogo
                .Include(g => g.Users)
                .Include(g => g.ServerNode)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task removeAsync(GameServer server)
        {
            contexto.servidoresJogo.Remove(server);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(GameServer server)
        {
            var local = contexto.Set<GameServer>()
                .Local
                .FirstOrDefault(entry => entry.Id == server.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(server).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
