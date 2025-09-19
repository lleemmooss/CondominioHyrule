using CondominioHyrule.Application.Medicao.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Medicao.Queries
{
    // Query/Request
    public class GetMedicaoByIdQuery : IRequest<MedicaoResponse>
    {
        public Guid Id { get; set; }

        public GetMedicaoByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetMedicaoByIdQueryHandler : IRequestHandler<GetMedicaoByIdQuery, MedicaoResponse>
    {
        private readonly IMedicaoDapperRepository _medicaoDapperRepository;

        public GetMedicaoByIdQueryHandler(IMedicaoDapperRepository medicaoDapperRepository)
        {
            _medicaoDapperRepository = medicaoDapperRepository;
        }

        public async Task<MedicaoResponse> Handle(GetMedicaoByIdQuery request, CancellationToken cancellationToken)
        {
            var medicao = await _medicaoDapperRepository.GetMedicaoById(request.Id);
            if (medicao == null) return null;

            return new MedicaoResponse
            {
                Id = medicao.Id,
                FuncionarioId = medicao.FuncionarioId,
                GasometroId = medicao.GasometroId,
                DataMedicao = medicao.DataMedicao,
                ValorConsumo = medicao.ValorConsumo,
                Periodicidade = medicao.Periodicidade
            };
        }
    }
}
