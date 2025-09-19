using CondominioHyrule.Application.Apartamento.Requests;
using CondominioHyrule.Application.Apartamento.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Apartamento.Commands
{
    public class CreateApartamentoCommand : CreateApartamentoRequest, IRequest<ApartamentoResponse>
    {

        public class CreateApartamentoCommandHandler
            : IRequestHandler<CreateApartamentoCommand, ApartamentoResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public CreateApartamentoCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<ApartamentoResponse> Handle(CreateApartamentoCommand request, CancellationToken cancellationToken)
            {

                var torre = await _unitOfWork.TorreRepository.GetTorre(request.TorreId);
                if (torre == null)
                {
                    throw new InvalidOperationException($"A seguinte torre não existe na base de dados: '{request.TorreId}'.");
                }
                var condominioId = torre.CondominioId;

                var newApartamento = new CondominioHyrule.Domain.Entities.Apartamento
                {
                   CondominioId = condominioId,
                   TorreId = request.TorreId,
                   Numero = request.Numero, 
                                     

                }; 

                await _unitOfWork.ApartamentoRepository.AddApartamento(newApartamento);
                await _unitOfWork.CommitAsync();

                return new ApartamentoResponse
                {
                    Id = newApartamento.Id,
                    CondominioId = newApartamento.CondominioId,
                    Condominio = newApartamento.Condominio,
                    TorreId = newApartamento.TorreId,
                    Torre = newApartamento.Torre,
                    Numero = newApartamento.Numero,
                   
                };
            }
        }
    }
}
