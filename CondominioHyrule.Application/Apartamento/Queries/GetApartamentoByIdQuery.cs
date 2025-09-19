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
    public class GetApartamentoByIdQuery : IRequest<ApartamentoResponse>
    {
        public Guid Id { get; set; }

        public GetApartamentoByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetApartamentoByIdQueryHandler : IRequestHandler<GetApartamentoByIdQuery, ApartamentoResponse>
    {
        private readonly IApartamentoDapperRepository _apartamentoDapperRepository;

        public GetApartamentoByIdQueryHandler(IApartamentoDapperRepository apartamentoDapperRepository)
        {
            _apartamentoDapperRepository = apartamentoDapperRepository;
        }

        public async Task<ApartamentoResponse> Handle(GetApartamentoByIdQuery request, CancellationToken cancellationToken)
        {
            var apartamento = await _apartamentoDapperRepository.GetApartamentoById(request.Id);
            if (apartamento == null) return null;

            return new ApartamentoResponse
            {
                Id = apartamento.Id,
                CondominioId = apartamento.CondominioId,
                Condominio = apartamento.Condominio,
                TorreId = apartamento.TorreId,
                Torre = apartamento.Torre,
                Numero = apartamento.Numero

            };
        }
    }
}
