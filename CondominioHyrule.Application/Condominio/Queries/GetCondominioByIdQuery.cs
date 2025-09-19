using CondominioHyrule.Application.Condominio.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Condominio.Queries
{
    // Query/Request
    public class GetCondominioByIdQuery : IRequest<CondominioResponse>
    {
        public Guid Id { get; set; }

        public GetCondominioByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetCondominioByIdQueryHandler : IRequestHandler<GetCondominioByIdQuery, CondominioResponse>
    {
        private readonly ICondominioDapperRepository _condominioDapperRepository;

        public GetCondominioByIdQueryHandler(ICondominioDapperRepository condominioDapperRepository)
        {
            _condominioDapperRepository = condominioDapperRepository;
        }

        public async Task<CondominioResponse> Handle(GetCondominioByIdQuery request, CancellationToken cancellationToken)
        {
            var condominio = await _condominioDapperRepository.GetCondominioById(request.Id);
            if (condominio == null) return null;

            return new CondominioResponse
            {
                Id = condominio.Id,
                Nome = condominio.Nome,
                Endereco = condominio.Endereco,
                Cep = condominio.Cep,
                Bairro = condominio.Bairro,
                Cidade = condominio.Cidade,
                Uf = condominio.Uf
            };
        }
    }
}
