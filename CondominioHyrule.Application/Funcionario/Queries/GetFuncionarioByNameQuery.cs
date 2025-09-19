using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Queries
{
    // Query/Request
    public class GetFuncionarioByNameQuery : IRequest<IEnumerable<FuncionarioResponse>>
    {
        public string Name { get; set; }

        public GetFuncionarioByNameQuery(string name)
        {
            Name = name;
        }
    }

    // Handler
    public class GetFuncionarioByNameQueryHandler
        : IRequestHandler<GetFuncionarioByNameQuery, IEnumerable<FuncionarioResponse>>
    {
        private readonly IFuncionarioDapperRepository _funcionarioDapperRepository;

        public GetFuncionarioByNameQueryHandler(IFuncionarioDapperRepository funcionarioDapperRepository)
        {
            _funcionarioDapperRepository = funcionarioDapperRepository;
        }

        public async Task<IEnumerable<FuncionarioResponse>> Handle(GetFuncionarioByNameQuery request, CancellationToken cancellationToken)
        {
            var funcionarios = await _funcionarioDapperRepository.GetFuncionariosByName(request.Name);

            if (funcionarios == null || !funcionarios.Any())
                return Enumerable.Empty<FuncionarioResponse>();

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
