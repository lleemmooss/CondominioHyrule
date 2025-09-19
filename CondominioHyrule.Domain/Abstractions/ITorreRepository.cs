using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface ITorreRepository
    {
        Task<IEnumerable<Torre>> GetAllTorres();

        Task<Torre> GetTorre(Guid torreId);

        Task<Torre> AddTorre(Torre torre);

        Task<Torre> UpdateTorre(Torre torre);

        Task<Torre> DeleteTorre(Guid torreId);
    }
}
