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
    public class GetTorreByIdentificacaoQuery : IRequest<IEnumerable<TorreResponse>>
    {
        public string Identificacao { get; set; }

        public GetTorreByIdentificacaoQuery(string identificacao)
        {
            Identificacao = identificacao;
        }
    }

    // Handler
    public class GetTorreByIdentificacaoQueryHandler
        : IRequestHandler<GetTorreByIdentificacaoQuery, IEnumerable<TorreResponse>>
    {
        private readonly ITorreDapperRepository _torreDapperRepository;

        public GetTorreByIdentificacaoQueryHandler(ITorreDapperRepository torreDapperRepository)
        {
            _torreDapperRepository = torreDapperRepository;
        }

        public async Task<IEnumerable<TorreResponse>> Handle(GetTorreByIdentificacaoQuery request, CancellationToken cancellationToken)
        {
            var torres = await _torreDapperRepository.GetTorresByName(request.Identificacao);

            if (torres == null || !torres.Any())
                return Enumerable.Empty<TorreResponse>();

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
