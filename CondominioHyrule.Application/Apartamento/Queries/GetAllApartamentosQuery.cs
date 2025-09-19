using CondominioHyrule.Application.Apartamento.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Apartamento.Queries
{
    // Query/Request
    public class GetAllApartamentoQuery : IRequest<IEnumerable<ApartamentoResponse>>
    {
    }

    // Handler
    public class GetAllApartamentoQueryHandler : IRequestHandler<GetAllApartamentoQuery, IEnumerable<ApartamentoResponse>>
    {
        private readonly IApartamentoDapperRepository _apartamentoDapperRepository;

        public GetAllApartamentoQueryHandler(IApartamentoDapperRepository apartamentoDapperRepository)
        {
            _apartamentoDapperRepository = apartamentoDapperRepository;
        }

        public async Task<IEnumerable<ApartamentoResponse>> Handle(GetAllApartamentoQuery request, CancellationToken cancellationToken)
        {
            var apartamentos = await _apartamentoDapperRepository.GetAllApartamentos();

            // Mapear para FuncionarioResponse
            return apartamentos.Select(f => new ApartamentoResponse
            {
                Id = f.Id,
                CondominioId = f.CondominioId,
                Condominio = f.Condominio,
                TorreId = f.TorreId,
                Torre = f.Torre,
                Numero = f.Numero
            });
        }
    }
}
