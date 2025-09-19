using CondominioHyrule.Application.Condominio.Requests;
using CondominioHyrule.Application.Condominio.Responses;
using CondominioHyrule.Application.Funcionario.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Domain.Enums;
using CondominioHyrule.UtilLibrary;
using MediatR;

public class CreateCondominioCommand : CreateCondominioRequest, IRequest<CondominioResponse>
{
    
    public class CreateCondominioCommandHandler
        : IRequestHandler<CreateCondominioCommand, CondominioResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCondominioCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CondominioResponse> Handle(CreateCondominioCommand request, CancellationToken cancellationToken)
        {
            
            var newCondominio = new Condominio (
                request.Nome,
                request.Endereco,
                request.Cep,
                request.Bairro,
                request.Cidade,
                request.Uf
            );



            await _unitOfWork.CondominioRepository.AddCondominio(newCondominio);
            await _unitOfWork.CommitAsync();

            return new CondominioResponse
            {
                Id = newCondominio.Id,
                Nome = newCondominio.Nome,
                Endereco = newCondominio.Endereco,
                Cep = newCondominio.Cep,
                Bairro = newCondominio.Bairro,
                Cidade = newCondominio.Cidade,
                Uf = newCondominio.Uf

            };
        }
    }
}
