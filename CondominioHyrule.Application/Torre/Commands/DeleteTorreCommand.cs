using CondominioHyrule.Application.Torre.Requests;
using CondominioHyrule.Application.Torre.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Commands
{
    public class DeleteTorreCommand : DeleteTorreRequest, IRequest<TorreResponse>
    {
        public class DeleteTorreCommandHandler : IRequestHandler<DeleteTorreCommand, TorreResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteTorreCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<TorreResponse> Handle(DeleteTorreCommand command, CancellationToken cancellationToken)
            {
                // Busca a torre
                var torre = await _unitOfWork.TorreRepository.GetTorre(command.Id);
                if (torre == null)
                    throw new InvalidOperationException("Torre não encontrada.");

                // Remove a torre
                await _unitOfWork.TorreRepository.DeleteTorre(torre.Id);
                await _unitOfWork.CommitAsync();

                // Retorna o funcionário deletado
                return new TorreResponse
                {
                    Id = torre.Id,
                    Identificacao = torre.Identificacao,
                    CondominioId = torre.CondominioId,
                    
                };
            }
        }
    }
}
