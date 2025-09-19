using CondominioHyrule.Application.Condominio.Requests;
using CondominioHyrule.Application.Condominio.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Condominio.Commands
{
    public class DeleteCondominioCommand : DeleteCondominioRequest, IRequest<CondominioResponse>
    {
        
        public class DeleteCondominioCommandHandler :  IRequestHandler<DeleteCondominioCommand, CondominioResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteCondominioCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<CondominioResponse> Handle(DeleteCondominioCommand command, CancellationToken cancellationToken)
            {
                // Busca o funcionário
                var condominio = await _unitOfWork.CondominioRepository.GetCondominio(command.Id);
                if (condominio == null)
                    throw new InvalidOperationException("Condominio não encontrado.");

                // Remove o funcionário
                await _unitOfWork.CondominioRepository.DeleteCondominio(condominio.Id);
                await _unitOfWork.CommitAsync();

                // Retorna o funcionário deletado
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
}
