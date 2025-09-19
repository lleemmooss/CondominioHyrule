using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface ICondominioDapperRepository
    {
        Task<IEnumerable<Condominio>> GetAllCondominios();
        Task<Condominio> GetCondominioById(Guid id);
        Task<IEnumerable<Condominio>> GetCondominiosByName(string name);
    }
}
