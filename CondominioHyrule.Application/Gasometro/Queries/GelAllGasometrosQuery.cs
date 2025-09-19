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
    public class GetAllGasometrosQuery : IRequest<IEnumerable<GasometroResponse>>
    {
    }

    // Handler
    public class GetAllGasometrosQueryHandler : IRequestHandler<GetAllGasometrosQuery, IEnumerable<GasometroResponse>>
    {
        private readonly IGasometroDapperRepository _gasometroDapperRepository;

        public GetAllGasometrosQueryHandler(IGasometroDapperRepository gasometroDapperRepository)
        {
            _gasometroDapperRepository = gasometroDapperRepository;
        }

        public async Task<IEnumerable<GasometroResponse>> Handle(GetAllGasometrosQuery request, CancellationToken cancellationToken)
        {
            var gasometros = await _gasometroDapperRepository.GetAllGasometros();

            // Mapear para FuncionarioResponse
            return gasometros.Select(f => new GasometroResponse
            {
                Id = f.Id,
                Identificador = f.Identificador,
                ApartamentoId = f.ApartamentoId
                
            });
        }
    }
}
