using CondominioHyrule.Application.Condominio.Requests;
using CondominioHyrule.Application.Condominio.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;

public class UpdateCondominioCommand : UpdateCondominioRequest, IRequest<CondominioResponse>
{
    public class UpdateCondominioCommandHandler : IRequestHandler<UpdateCondominioCommand, CondominioResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCondominioCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CondominioResponse> Handle(UpdateCondominioCommand request, CancellationToken cancellationToken)
        {
            var condominio = await _unitOfWork.CondominioRepository.GetCondominio(request.Id);
            if (condominio == null)
                throw new InvalidOperationException("Condominio não encontrado");

            
            // Atualiza campos exceto a senha
            condominio.Nome = request.Nome;
            condominio.Id = request.Id;
            condominio.Endereco = request.Endereco;
            condominio.Cep = request.Cep;
            condominio.Cidade = request.Cidade;
            condominio.Uf = request.Uf;

            await _unitOfWork.CondominioRepository.UpdateCondominio(condominio);
            await _unitOfWork.CommitAsync();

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
