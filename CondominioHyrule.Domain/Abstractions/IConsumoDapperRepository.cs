using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IConsumoDapperRepository
    {
        Task<decimal> GetConsumoByApartamento(Guid apartamentoId, DateTime dataInicio, DateTime dataFim);
        Task<decimal> GetConsumoByTorre(Guid torreId, DateTime dataInicio, DateTime dataFim);
        Task<decimal> GetConsumoByCondominio(Guid condominioId, DateTime dataInicio, DateTime dataFim);
    }
}

