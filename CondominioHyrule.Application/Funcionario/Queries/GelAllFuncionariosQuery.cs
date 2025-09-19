using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Queries
{
    // Query/Request
    public class GetAllCondominiosQuery : IRequest<IEnumerable<FuncionarioResponse>>
    {
    }

    // Handler
    public class GetAllFuncionariosQueryHandler : IRequestHandler<GetAllCondominiosQuery, IEnumerable<FuncionarioResponse>>
    {
        private readonly IFuncionarioDapperRepository _funcionarioDapperRepository;

        public GetAllFuncionariosQueryHandler(IFuncionarioDapperRepository funcionarioDapperRepository)
        {
            _funcionarioDapperRepository = funcionarioDapperRepository;
        }

        public async Task<IEnumerable<FuncionarioResponse>> Handle(GetAllCondominiosQuery request, CancellationToken cancellationToken)
        {
            var funcionarios = await _funcionarioDapperRepository.GetAllFuncionarios();

            // Mapear para FuncionarioResponse
            return funcionarios.Select(f => new FuncionarioResponse
            {
                Id = f.Id,
                Nome = f.Nome,
                Username = f.Username,
                UserRole = f.UserRole
            });
        }
    }
}
