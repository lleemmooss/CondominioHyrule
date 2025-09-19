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
    public class DeleteGasometroCommand : GasometroDeleteRequest, IRequest<GasometroResponse>
    {
        public class DeleteGasometroCommandHandler : IRequestHandler<DeleteGasometroCommand, GasometroResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteGasometroCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<GasometroResponse> Handle(DeleteGasometroCommand command, CancellationToken cancellationToken)
            {
                // Busca a torre
                var gasometro = await _unitOfWork.GasometroRepository.GetGasometro(command.Id);
                if (gasometro == null)
                    throw new InvalidOperationException("Gasometro não encontrado.");

                // Remove a torre
                await _unitOfWork.GasometroRepository.DeleteGasometro(gasometro.Id);
                await _unitOfWork.CommitAsync();

                // Retorna o funcionário deletado
                return new GasometroResponse
                {
                    Id = gasometro.Id,
                    Identificador = gasometro.Identificador,
                    ApartamentoId = gasometro.ApartamentoId
                };
            }
        }
    }
}
