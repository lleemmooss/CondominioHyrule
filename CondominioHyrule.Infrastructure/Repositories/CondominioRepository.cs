using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class CondominioRepository : ICondominioRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public CondominioRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Condominio> AddCondominio(Condominio condominio)
        {
            if (condominio == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(condominio);
            return condominio;
        }

        public async Task<Condominio> DeleteCondominio(Guid condominioId)
        {
            var condominio = await _condominioDbContext.condominios.FindAsync(condominioId);
            if (condominio == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(condominio);
            return condominio;
        }

        public async Task<Condominio> GetCondominio(Guid condominioId)
        {
            var condominio = await _condominioDbContext.condominios.FindAsync(condominioId);
            if (condominio == null)
                throw new InvalidOperationException();
            _condominioDbContext.condominios.FindAsync(condominioId);
            return condominio;
        }

        public async Task<IEnumerable<Condominio>> GetAllCondominios()
        {
            var condominioList = await _condominioDbContext.condominios.ToListAsync();
            return condominioList ?? Enumerable.Empty<Condominio>();
        }

        public async Task<Condominio> UpdateCondominio(Condominio condominio)
        {
            if (condominio == null)
                throw new InvalidOperationException();
            _condominioDbContext.condominios.Update(condominio);
            return condominio;
        }
    }
}
