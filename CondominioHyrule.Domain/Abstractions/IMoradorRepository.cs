using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IMoradorRepository
    {
        Task<IEnumerable<Morador>> GetAllMoradores();

        Task<Morador> GetMorador(Guid moradorId);

        Task<Morador> AddMorador(Morador morador);

        Task<Morador> UpdateMorador(Morador morador);

        Task<Morador> DeleteMorador(Guid moradorId);
    }
}
