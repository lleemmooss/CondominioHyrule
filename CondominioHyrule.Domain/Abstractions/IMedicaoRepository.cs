using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IMedicaoRepository
    {
        Task<IEnumerable<Medicao>> GetAllMedicoes();

        Task<Medicao> GetMedicao(Guid medicaoId);

        Task<Medicao> AddMedicao(Medicao medicao);

        Task<Medicao> UpdateMedicao(Medicao medicao);

        Task<Medicao> DeleteMedicao(Guid medicaoId);
    }
}
