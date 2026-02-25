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
    public class UserRepositorio
    {
        private EmpresaContexto contexto;

        public UserRepositorio(EmpresaContexto contexto)
        {
            this.contexto = contexto;
        }

        public async Task<User> addAsync(User user)
        {
            await contexto.usuarios.AddAsync(user);
            await contexto.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> getAllAsync(Expression<Func<User, bool>> expression)
        {
            return await contexto.usuarios
                .Where(expression)
                .OrderBy(u => u.Name)
                .ToListAsync();
        }

        public async Task<User?> getAsync(Guid id)
        {
            return await contexto.usuarios
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task removeAsync(User user)
        {
            contexto.usuarios.Remove(user);
            await contexto.SaveChangesAsync();
        }

        public async Task updateAsync(User user)
        {
            var local = contexto.Set<User>()
                .Local
                .FirstOrDefault(entry => entry.Id == user.Id);

            if (local != null)
                contexto.Entry(local).State = EntityState.Detached;

            contexto.Entry(user).State = EntityState.Modified;
            await contexto.SaveChangesAsync();
        }
    }
}
