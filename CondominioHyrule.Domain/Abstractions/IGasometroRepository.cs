using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IGasometroRepository
    {
        Task<IEnumerable<Gasometro>> GetAllGasometros();

        Task<Gasometro> GetGasometro(Guid gasometroId);

        Task<Gasometro> AddGasometro(Gasometro gasometro);

        void UpdateGasometro(Gasometro gasometro);

        Task<Gasometro> DeleteGasometro(Guid gasometroId);
    }
}
