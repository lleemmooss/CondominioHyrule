using CondominioHyrule.Application.Gasometro.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Gasometro.Queries
{
    // Query/Request
    public class GetGasometroByIdQuery : IRequest<GasometroResponse>
    {
        public Guid Id { get; set; }

        public GetGasometroByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetGasometroByIdQueryHandler : IRequestHandler<GetGasometroByIdQuery, GasometroResponse>
    {
        private readonly IGasometroDapperRepository _gasometroDapperRepository;

        public GetGasometroByIdQueryHandler(IGasometroDapperRepository gasometroDapperRepository)
        {
            _gasometroDapperRepository = gasometroDapperRepository;
        }

        public async Task<GasometroResponse> Handle(GetGasometroByIdQuery request, CancellationToken cancellationToken)
        {
            var gasometro = await _gasometroDapperRepository.GetGasometroById(request.Id);
            if (gasometro == null) return null;

            return new GasometroResponse
            {
                Id = gasometro.Id,
                Identificador = gasometro.Identificador,
                ApartamentoId = gasometro.ApartamentoId
            };
        }
    }
}
