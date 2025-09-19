using CondominioHyrule.Application.Torre.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Queries
{
    // Query/Request
    public class GetAllTorresQuery : IRequest<IEnumerable<TorreResponse>>
    {
    }

    // Handler
    public class GetAllTorresQueryHandler : IRequestHandler<GetAllTorresQuery, IEnumerable<TorreResponse>>
    {
        private readonly ITorreDapperRepository _torreDapperRepository;

        public GetAllTorresQueryHandler(ITorreDapperRepository torreDapperRepository)
        {
            _torreDapperRepository = torreDapperRepository;
        }

        public async Task<IEnumerable<TorreResponse>> Handle(GetAllTorresQuery request, CancellationToken cancellationToken)
        {
            var torres = await _torreDapperRepository.GetAllTorres();

            // Mapear para FuncionarioResponse
            return torres.Select(f => new TorreResponse
            {
                Id = f.Id,
                Identificacao = f.Identificacao,
                CondominioId = f.CondominioId,
                Condominio = f.Condominio
            });
        }
    }
}
