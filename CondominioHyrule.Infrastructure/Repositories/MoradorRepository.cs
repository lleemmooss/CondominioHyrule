using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class MoradorRepository : IMoradorRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public MoradorRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Morador> AddMorador(Morador morador)
        {
            if (morador == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(morador);
            return morador;
        }

        public async Task<Morador> DeleteMorador(Guid moradorId)
        {
            var morador = await _condominioDbContext.moradores.FindAsync(moradorId);
            if (morador == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(morador);
            return morador;
        }

        public async Task<Morador> GetMorador(Guid moradorId)
        {
            var morador = await _condominioDbContext.moradores.FindAsync(moradorId);
            if (morador == null)
                throw new InvalidOperationException();
            _condominioDbContext.moradores.FindAsync(moradorId);
            return morador;
        }

        public async Task<IEnumerable<Morador>> GetAllMoradores()
        {
            var moradoresList = await _condominioDbContext.moradores.ToListAsync();
            return moradoresList ?? Enumerable.Empty<Morador>();
        }

        public async Task<Morador> UpdateMorador(Morador morador)
        {
            if (morador == null)
                throw new InvalidOperationException();
            _condominioDbContext.moradores.Update(morador);
            return morador;
        }
    }
}
