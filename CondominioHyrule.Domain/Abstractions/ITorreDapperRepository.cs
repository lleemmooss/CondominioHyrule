using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface ITorreDapperRepository  
    {
        Task<IEnumerable<Torre>> GetAllTorres();
        Task<Torre> GetTorreById(Guid id);
        Task<IEnumerable<Torre>> GetTorresByName(string identificacao);
    }
}
