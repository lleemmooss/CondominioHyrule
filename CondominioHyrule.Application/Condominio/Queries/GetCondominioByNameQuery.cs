using CondominioHyrule.Application.Condominio.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Condominio.Queries
{
    // Query/Request
    public class GetCondominioByNameQuery : IRequest<IEnumerable<CondominioResponse>>
    {
        public string Name { get; set; }

        public GetCondominioByNameQuery(string name)
        {
            Name = name;
        }
    }

    // Handler
    public class GetCondominioByNameQueryHandler
        : IRequestHandler<GetCondominioByNameQuery, IEnumerable<CondominioResponse>>
    {
        private readonly ICondominioDapperRepository _condominioDapperRepository;

        public GetCondominioByNameQueryHandler(ICondominioDapperRepository condominioDapperRepository)
        {
            _condominioDapperRepository = condominioDapperRepository;
        }

        public async Task<IEnumerable<CondominioResponse>> Handle(GetCondominioByNameQuery request, CancellationToken cancellationToken)
        {
            var condominios = await _condominioDapperRepository.GetCondominiosByName(request.Name);

            if (condominios == null || !condominios.Any())
                return Enumerable.Empty<CondominioResponse>();

            return condominios.Select(f => new CondominioResponse
            {
                Id = f.Id,
                Nome = f.Nome,
                Endereco = f.Endereco,
                Cep = f.Cep,
                Bairro = f.Bairro,
                Cidade = f.Cidade,
                Uf = f.Uf
            });
        }
    }
}
