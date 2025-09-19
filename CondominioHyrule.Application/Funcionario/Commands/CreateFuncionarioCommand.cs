using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.UtilLibrary;
using MediatR;

public class CreateFuncionarioCommand : IRequest<FuncionarioResponse>
{
    public string Nome { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public CondominioHyrule.Domain.Enums.UserRole UserRole { get; set; }

    public class CreateFuncionarioCommandHandler
        : IRequestHandler<CreateFuncionarioCommand, FuncionarioResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateFuncionarioCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FuncionarioResponse> Handle(CreateFuncionarioCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.FuncionarioRepository
                .GetFuncionarioByUsername(request.Username);

            if (existing != null)
                throw new InvalidOperationException($"Já existe um funcionário com o username '{request.Username}'.");

            var hashedPassword = PasswordHelper.HashPassword(request.Password);
            var newFuncionario = new CondominioHyrule.Domain.Entities.Funcionario(
                request.Nome,
                request.Username,
                hashedPassword,
                request.UserRole
            );

                       

            await _unitOfWork.FuncionarioRepository.AddFuncionario(newFuncionario);
            await _unitOfWork.CommitAsync();

            return new FuncionarioResponse
            {
                Id = newFuncionario.Id,
                Nome = newFuncionario.Nome,
                Username = newFuncionario.Username,
                UserRole = newFuncionario.UserRole
            };
        }
    }
}
