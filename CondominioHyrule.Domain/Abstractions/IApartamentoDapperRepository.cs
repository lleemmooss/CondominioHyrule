using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IApartamentoDapperRepository
    {
        Task<IEnumerable<Apartamento>> GetAllApartamentos();
        Task<Apartamento> GetApartamentoById(Guid id);
    }
}
