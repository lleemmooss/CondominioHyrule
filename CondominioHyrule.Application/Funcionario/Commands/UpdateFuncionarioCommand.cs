using CondominioHyrule.Application.Funcionario.Requests;
using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;

public class UpdateFuncionarioCommand : UpdateFuncionarioRequest, IRequest<FuncionarioResponse>
{
    public class UpdateFuncionarioCommandHandler : IRequestHandler<UpdateFuncionarioCommand, FuncionarioResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateFuncionarioCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FuncionarioResponse> Handle(UpdateFuncionarioCommand request, CancellationToken cancellationToken)
        {
            var funcionario = await _unitOfWork.FuncionarioRepository.GetFuncionario(request.Id);
            if (funcionario == null)
                throw new InvalidOperationException("Funcionário não encontrado");

            // Verifica se username já existe em outro funcionário
            var existing = await _unitOfWork.FuncionarioRepository.GetFuncionarioByUsername(request.Username);
            if (existing != null && existing.Id != request.Id)
                throw new InvalidOperationException("Username já cadastrado");

            // Atualiza campos exceto a senha
            funcionario.Nome = request.Nome;
            funcionario.Username = request.Username;
            funcionario.UserRole = request.UserRole;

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
