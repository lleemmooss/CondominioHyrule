using CondominioHyrule.Application.Funcionario.Requests;
using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.UtilLibrary;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Commands
{
    public class UpdateFuncionarioPasswordCommand : IRequest<FuncionarioResponse>
    {
        public UpdateFuncionarioPasswordRequest Request { get; set; }

        public class UpdateFuncionarioPasswordCommandHandler : IRequestHandler<UpdateFuncionarioPasswordCommand, FuncionarioResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public UpdateFuncionarioPasswordCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<FuncionarioResponse> Handle(UpdateFuncionarioPasswordCommand command, CancellationToken cancellationToken)
            {
                // Busca o funcionário pelo Id
                var funcionario = await _unitOfWork.FuncionarioRepository.GetFuncionarioByUsername(command.Request.Username);
                if (funcionario == null)
                    throw new InvalidOperationException("Funcionário não encontrado.");

                // Aplica hash na nova senha
                funcionario.Password = PasswordHelper.HashPassword(command.Request.NewPassword);

                // Atualiza o funcionário
                await _unitOfWork.FuncionarioRepository.UpdateFuncionario(funcionario);
                await _unitOfWork.CommitAsync();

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
