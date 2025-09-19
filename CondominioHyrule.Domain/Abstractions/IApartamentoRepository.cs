using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IApartamentoRepository
    {
        Task<IEnumerable<Apartamento>> GetAllApartamentos();

        Task<Apartamento> GetApartamento(Guid apartamentoId);

        Task<Apartamento> AddApartamento(Apartamento apartamento);

        Task<Apartamento> UpdateApartamento(Apartamento apartamento);

        Task<Apartamento> DeleteApartamento(Guid apartamentoId);
    }
}
