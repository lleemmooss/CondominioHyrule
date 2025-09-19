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
    public class UpdateApartamentoCommand : UpdateApartamentoRequest, IRequest<ApartamentoResponse>
    {
        public class UpdateApartamentoCommandHandler : IRequestHandler<UpdateApartamentoCommand, ApartamentoResponse>
        {
            
            private readonly IUnitOfWork _unitOfWork;

            public UpdateApartamentoCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<ApartamentoResponse> Handle(UpdateApartamentoCommand request, CancellationToken cancellationToken)
            {
                var apartamento = await _unitOfWork.ApartamentoRepository.GetApartamento(request.Id);
                if (apartamento == null)
                    throw new InvalidOperationException("Apartamento não encontrado");

                var torre = await _unitOfWork.TorreRepository.GetTorre(request.TorreId);
                if (torre == null)
                {
                    throw new InvalidOperationException($"A seguinte torre não existe na base de dados: '{request.TorreId}'.");
                }

                var condominioId = torre.CondominioId;

                apartamento.CondominioId = condominioId;
                apartamento.TorreId = request.TorreId;
                apartamento.Numero = request.Numero;
                
                await _unitOfWork.ApartamentoRepository.UpdateApartamento(apartamento);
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
