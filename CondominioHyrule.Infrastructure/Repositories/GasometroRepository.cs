using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Infrastructure.Context;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class GasometroRepository : IGasometroRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public GasometroRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Gasometro> AddGasometro(Gasometro gasometro)
        {
            if (gasometro == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(gasometro);
            return gasometro;
        }

        public async Task<Gasometro> DeleteGasometro(Guid gasometroId)
        {
            var gasometro = await _condominioDbContext.gasometros.FindAsync(gasometroId);
            if (gasometro == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(gasometro);
            return gasometro;
        }

        public async Task<Gasometro> GetGasometro(Guid gasometroId)
        {
            var gasometro = await _condominioDbContext.gasometros.FindAsync(gasometroId);
            if (gasometro == null)
                throw new InvalidOperationException();
            _condominioDbContext.gasometros.FindAsync(gasometroId);
            return gasometro;
        }

        public async Task<IEnumerable<Gasometro>> GetAllGasometros()
        {
            var gasometrosList = await _condominioDbContext.gasometros.ToListAsync();
            return gasometrosList ?? Enumerable.Empty<Gasometro>();
        }

        public async void UpdateGasometro(Gasometro gasometro)
        {
            if (gasometro == null)
                throw new InvalidOperationException();
            _condominioDbContext.gasometros.Update(gasometro);

        }
    }
}

