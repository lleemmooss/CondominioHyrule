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
    public class CreateMedicaoCommand : CreateMedicaoRequest, IRequest<MedicaoResponse>
    {

        public class CreateMedicaoCommandHandler
            : IRequestHandler<CreateMedicaoCommand, MedicaoResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public CreateMedicaoCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<MedicaoResponse> Handle(CreateMedicaoCommand request, CancellationToken cancellationToken)
            {

                var newMedicao = new CondominioHyrule.Domain.Entities.Medicao
                {
                    GasometroId = request.GasometroId,
                    FuncionarioId = request.FuncionarioId,
                    DataMedicao = (DateTime) request.DataMedicao,
                    ValorConsumo = (decimal) request.ValorConsumo,
                    Periodicidade = request.Periodicidade
                };



                await _unitOfWork.MedicaoRepository.AddMedicao(newMedicao);
                await _unitOfWork.CommitAsync();

                return new MedicaoResponse
                {
                    Id = newMedicao.Id,
                    FuncionarioId = newMedicao.FuncionarioId,
                    DataMedicao = newMedicao.DataMedicao,
                    ValorConsumo = newMedicao.ValorConsumo,
                    Periodicidade = newMedicao.Periodicidade
                    
                };
            }
        }
    }
}
