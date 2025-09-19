using CondominioHyrule.Application.Funcionario.Requests;
using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Commands
{
    public class DeleteFuncionarioCommand : IRequest<FuncionarioResponse>
    {
        public DeleteFuncionarioRequest Request { get; set; }

        public class DeleteFuncionarioCommandHandler : IRequestHandler<DeleteFuncionarioCommand, FuncionarioResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteFuncionarioCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<FuncionarioResponse> Handle(DeleteFuncionarioCommand command, CancellationToken cancellationToken)
            {
                // Busca o funcionário
                var funcionario = await _unitOfWork.FuncionarioRepository.GetFuncionario(command.Request.Id);
                if (funcionario == null)
                    throw new InvalidOperationException("Funcionário não encontrado.");

                // Remove o funcionário
                await _unitOfWork.FuncionarioRepository.DeleteFuncionario(funcionario.Id);
                await _unitOfWork.CommitAsync();

                // Retorna o funcionário deletado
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
}
