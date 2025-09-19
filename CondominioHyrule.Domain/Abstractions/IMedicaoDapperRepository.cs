using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IMedicaoDapperRepository
    {
        Task<IEnumerable<Medicao>> GetAllMedicoes();
        Task<Medicao> GetMedicaoById(Guid id);
        Task<IEnumerable<Medicao>> GetMedicoesByName(string name);

        Task<IEnumerable<Medicao>> GetMedicoesByTorre(Guid torreId);
        Task<IEnumerable<Medicao>> GetMedicoesByApartamento(Guid apartamentoId);
        Task<IEnumerable<Medicao>> GetMedicoesByCondominio(Guid condominioId);
    }
}
