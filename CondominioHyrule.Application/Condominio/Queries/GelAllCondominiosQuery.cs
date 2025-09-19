using CondominioHyrule.Application.Condominio.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Condominio.Queries
{
    // Query/Request
    public class GetAllCondominiosQuery : IRequest<IEnumerable<CondominioResponse>>
    {
    }

    // Handler
    public class GetAllCondominiosQueryHandler : IRequestHandler<GetAllCondominiosQuery, IEnumerable<CondominioResponse>>
    {
        private readonly ICondominioDapperRepository _condominioDapperRepository;

        public GetAllCondominiosQueryHandler(ICondominioDapperRepository condominioDapperRepository)
        {
            _condominioDapperRepository = condominioDapperRepository;
        }

        public async Task<IEnumerable<CondominioResponse>> Handle(GetAllCondominiosQuery request, CancellationToken cancellationToken)
        {
            var condominios = await _condominioDapperRepository.GetAllCondominios();

            // Mapear para FuncionarioResponse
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
