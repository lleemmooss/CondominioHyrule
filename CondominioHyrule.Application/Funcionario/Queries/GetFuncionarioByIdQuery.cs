using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Queries
{
    // Query/Request
    public class GetFuncionarioByIdQuery : IRequest<FuncionarioResponse>
    {
        public Guid Id { get; set; }

        public GetFuncionarioByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetFuncionarioByIdQueryHandler : IRequestHandler<GetFuncionarioByIdQuery, FuncionarioResponse>
    {
        private readonly IFuncionarioDapperRepository _funcionarioDapperRepository;

        public GetFuncionarioByIdQueryHandler(IFuncionarioDapperRepository funcionarioDapperRepository)
        {
            _funcionarioDapperRepository = funcionarioDapperRepository;
        }

        public async Task<FuncionarioResponse> Handle(GetFuncionarioByIdQuery request, CancellationToken cancellationToken)
        {
            var funcionario = await _funcionarioDapperRepository.GetFuncionarioById(request.Id);
            if (funcionario == null) return null;

            return new FuncionarioResponse
            {
                Id = funcionario.Id,
                Nome = funcionario.Nome,
                Username = funcionario.Username,
                UserRole = funcionario.UserRole
            };
        }
    }
}
