using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface ICondominioRepository
    {
        Task<IEnumerable<Condominio>> GetAllCondominios();

        Task<Condominio> GetCondominio(Guid condominioId);

        Task<Condominio> AddCondominio(Condominio condominio);

        Task<Condominio> UpdateCondominio(Condominio condominio);

        Task<Condominio> DeleteCondominio(Guid condominioId);
    }
}
