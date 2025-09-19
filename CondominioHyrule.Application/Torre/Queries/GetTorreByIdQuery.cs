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
    public class GetTorreByIdQuery : IRequest<TorreResponse>
    {
        public Guid Id { get; set; }

        public GetTorreByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetTorreByIdQueryHandler : IRequestHandler<GetTorreByIdQuery, TorreResponse>
    {
        private readonly ITorreDapperRepository _torreDapperRepository;

        public GetTorreByIdQueryHandler(ITorreDapperRepository torreDapperRepository)
        {
            _torreDapperRepository = torreDapperRepository;
        }

        public async Task<TorreResponse> Handle(GetTorreByIdQuery request, CancellationToken cancellationToken)
        {
            var torre = await _torreDapperRepository.GetTorreById(request.Id);
            if (torre == null) return null;

            return new TorreResponse
            {
                Id = torre.Id,
                Identificacao = torre.Identificacao,
                CondominioId = torre.CondominioId,
                Condominio = torre.Condominio
            };
        }
    }
}
