using CondominioHyrule.Application.Medicao.Requests;
using CondominioHyrule.Application.Medicao.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Medicao.Commands
{
    public class DeleteMedicaoCommand : DeleteMedicaoRequest, IRequest<MedicaoResponse>
    {
        public class DeleteMedicaoCommandHandler : IRequestHandler<DeleteMedicaoCommand, MedicaoResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteMedicaoCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<MedicaoResponse> Handle(DeleteMedicaoCommand command, CancellationToken cancellationToken)
            {
                
                var medicao = await _unitOfWork.MedicaoRepository.GetMedicao(command.Id);
                if (medicao == null)
                    throw new InvalidOperationException("Medicao não encontrada.");

                // Remove a torre
                await _unitOfWork.MedicaoRepository.DeleteMedicao(medicao.Id);
                await _unitOfWork.CommitAsync();

                // Retorna o funcionário deletado
                return new MedicaoResponse
                {
                    Id = medicao.Id,
                    FuncionarioId = medicao.FuncionarioId,
                    DataMedicao = medicao.DataMedicao,
                    ValorConsumo = medicao.ValorConsumo,
                    Periodicidade = medicao.Periodicidade

                };
            }
        }
    }
}
