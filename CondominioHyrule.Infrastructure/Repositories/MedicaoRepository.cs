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
    public class MedicaoRepository : IMedicaoRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public MedicaoRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Medicao> AddMedicao(Medicao medicao)
        {
            if (medicao == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(medicao);
            return medicao;
        }

        public async Task<Medicao> DeleteMedicao(Guid medicaoId)
        {
            var medicao = await _condominioDbContext.medicoes.FindAsync(medicaoId);
            if (medicao == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(medicao);
            return medicao;
        }

        public async Task<Medicao> GetMedicao(Guid medicaoId)
        {
            var medicao = await _condominioDbContext.medicoes.FindAsync(medicaoId);
            if (medicao == null)
                throw new InvalidOperationException();
            _condominioDbContext.moradores.FindAsync(medicaoId);
            return medicao;
        }

        public async Task<IEnumerable<Medicao>> GetAllMedicoes()
        {
            var medicoesList = await _condominioDbContext.medicoes.ToListAsync();
            return medicoesList ?? Enumerable.Empty<Medicao>();
        }

        public async Task<Medicao> UpdateMedicao(Medicao medicao)
        {
            if (medicao == null)
                throw new InvalidOperationException();
            _condominioDbContext.medicoes.Update(medicao);
            return medicao;

        }
    }
}
