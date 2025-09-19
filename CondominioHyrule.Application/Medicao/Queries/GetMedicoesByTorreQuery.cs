using CondominioHyrule.Application.Medicao.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Medicao.Queries
{
    // Query/Request
    public class GetMedicoesByTorreQuery : IRequest<IEnumerable<MedicaoResponse>>
    {
        public Guid TorreId { get; set; }

        public GetMedicoesByTorreQuery(Guid torreId)
        {
            TorreId = torreId;
        }
    }

    // Handler
    public class GetMedicoesByTorreQueryHandler : IRequestHandler<GetMedicoesByTorreQuery, IEnumerable<MedicaoResponse>>
    {
        private readonly IMedicaoDapperRepository _medicaoDapperRepository;

        public GetMedicoesByTorreQueryHandler(IMedicaoDapperRepository medicaoDapperRepository)
        {
            _medicaoDapperRepository = medicaoDapperRepository;
        }

        public async Task<IEnumerable<MedicaoResponse>> Handle(GetMedicoesByTorreQuery request, CancellationToken cancellationToken)
        {
            var medicoes = await _medicaoDapperRepository.GetMedicoesByTorre(request.TorreId);

            var response = new List<MedicaoResponse>();
            foreach (var medicao in medicoes)
            {
                response.Add(new MedicaoResponse
                {
                    Id = medicao.Id,
                    FuncionarioId = medicao.FuncionarioId,
                    GasometroId = medicao.GasometroId,
                    DataMedicao = medicao.DataMedicao,
                    ValorConsumo = medicao.ValorConsumo,
                    Periodicidade = medicao.Periodicidade
                });
            }

            return response;
        }
    }
}
