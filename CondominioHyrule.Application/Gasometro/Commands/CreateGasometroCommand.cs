using CondominioHyrule.Application.Gasometro.Requests;
using CondominioHyrule.Application.Gasometro.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Gasometro.Commands
{
    public class CreateGasometroCommand : GasometroCreateRequest, IRequest<GasometroResponse>
    {

        public class CreateGasometroCommandHandler
            : IRequestHandler<CreateGasometroCommand, GasometroResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public CreateGasometroCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<GasometroResponse> Handle(CreateGasometroCommand request, CancellationToken cancellationToken)
            {

                var apartamento = await _unitOfWork.ApartamentoRepository.GetApartamento(request.ApartamentoId);
                if (apartamento == null)
                    throw new InvalidOperationException("Apartamento não encontrado");
                
                var identificador = "G-" + apartamento.Condominio.Nome.Replace(" ", "") + "-"
                                         + apartamento.Torre.Identificacao.Replace(" ", "") +"-"
                                         + apartamento.Numero.ToString();
                var newGasometro = new CondominioHyrule.Domain.Entities.Gasometro
                {
                    Identificador = identificador,
                    ApartamentoId = request.ApartamentoId
                };



                await _unitOfWork.GasometroRepository.AddGasometro(newGasometro);
                await _unitOfWork.CommitAsync();

                return new GasometroResponse
                {
                    Id = newGasometro.Id,
                    Identificador = newGasometro.Identificador,
                    ApartamentoId = newGasometro.ApartamentoId
                };
            }
        }
    }
}
