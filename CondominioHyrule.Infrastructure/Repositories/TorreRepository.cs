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
    public class TorreRepository : ITorreRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public TorreRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Torre> AddTorre(Torre torre)
        {
            if (torre == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(torre);
            return torre;
        }

        public async Task<Torre> DeleteTorre(Guid torreId)
        {
            var torre = await _condominioDbContext.torres.FindAsync(torreId);
            if (torre == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(torre);
            return torre;
        }

        public async Task<Torre> GetTorre(Guid torreId)
        {
            var torre = await _condominioDbContext.torres.FindAsync(torreId);
            if (torre == null)
                throw new InvalidOperationException();
            _condominioDbContext.torres.FindAsync(torreId);
            return torre;
        }

        public async Task<IEnumerable<Torre>> GetAllTorres()
        {
            var torresList = await _condominioDbContext.torres.ToListAsync();
            return torresList ?? Enumerable.Empty<Torre>();
        }

        public async Task<Torre> UpdateTorre(Torre torre)
        {
            if (torre == null)
                throw new InvalidOperationException();
            _condominioDbContext.torres.Update(torre);
            return torre;
        }
    }
}
