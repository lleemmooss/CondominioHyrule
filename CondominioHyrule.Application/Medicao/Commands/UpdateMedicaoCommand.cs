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
    public class UpdateMedicaoCommand : UpdateMedicaoRequest, IRequest<MedicaoResponse>
    {
        public class UpdateMedicaoCommandHandler : IRequestHandler<UpdateMedicaoCommand, MedicaoResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public UpdateMedicaoCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<MedicaoResponse> Handle(UpdateMedicaoCommand request, CancellationToken cancellationToken)
            {
                var medicao = await _unitOfWork.MedicaoRepository.GetMedicao(request.Id);
                if (medicao == null)
                    throw new InvalidOperationException("Apartamento não encontrado");

                medicao.Id = request.Id;
                medicao.GasometroId = request.GasometroId;
                medicao.FuncionarioId = request.FuncionarioId;
                medicao.ValorConsumo = request.ValorConsumo;
                medicao.DataMedicao = request.DataMedicao;
                medicao.Periodicidade = request.Periodicidade;

                await _unitOfWork.MedicaoRepository.UpdateMedicao(medicao);
                await _unitOfWork.CommitAsync();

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
