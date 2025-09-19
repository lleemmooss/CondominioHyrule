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
    public class ApartamentoRepository : IApartamentoRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public ApartamentoRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Apartamento> AddApartamento(Apartamento apartamento)
        {
            if (apartamento == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(apartamento);
            return apartamento;
        }

        public async Task<Apartamento> DeleteApartamento(Guid apartamentoId)
        {
            var apartamento = await _condominioDbContext.apartamentos.FindAsync(apartamentoId);
            if (apartamento == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(apartamento);
            return apartamento;
        }

        public async Task<Apartamento> GetApartamento(Guid apartamentoId)
        {
            var apartamento = await _condominioDbContext.apartamentos
                .Include(a => a.Condominio)
                .Include(a => a.Torre)
                .FirstOrDefaultAsync(a => a.Id == apartamentoId);

            if (apartamento == null)
                throw new InvalidOperationException("Apartamento não encontrado");

            return apartamento;
        }

        public async Task<IEnumerable<Apartamento>> GetAllApartamentos()
        {
            var apartamentoList = await _condominioDbContext.apartamentos.ToListAsync();
            return apartamentoList ?? Enumerable.Empty<Apartamento>();
        }

        public async Task<Apartamento> UpdateApartamento(Apartamento apartamento)
        {
            if (apartamento == null)
                throw new InvalidOperationException();
            _condominioDbContext.apartamentos.Update(apartamento);
            return apartamento;

        }
    }
}
