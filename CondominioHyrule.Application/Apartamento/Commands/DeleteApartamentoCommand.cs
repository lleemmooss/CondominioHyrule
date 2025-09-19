using CondominioHyrule.Application.Apartamento.Requests;
using CondominioHyrule.Application.Apartamento.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Apartamento.Commands
{
    public class DeleteApartamentoCommand : DeleteApartamentoRequest, IRequest<ApartamentoResponse>
    {
        public class DeleteApartamentoCommandHandler : IRequestHandler<DeleteApartamentoCommand, ApartamentoResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteApartamentoCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<ApartamentoResponse> Handle(DeleteApartamentoCommand command, CancellationToken cancellationToken)
            {
                
                var apartamento = await _unitOfWork.ApartamentoRepository.GetApartamento(command.Id);
                if (apartamento == null)
                    throw new InvalidOperationException("Apartamento não encontrado.");

                
                await _unitOfWork.ApartamentoRepository.DeleteApartamento(apartamento.Id);
                await _unitOfWork.CommitAsync();

                
                return new ApartamentoResponse
                {
                    Id = apartamento.Id,
                    CondominioId = apartamento.CondominioId,
                    Condominio = apartamento.Condominio,
                    TorreId = apartamento.TorreId,
                    Torre = apartamento.Torre,
                    Numero = apartamento.Numero,
                    
                };
            }
        }
    }
}
