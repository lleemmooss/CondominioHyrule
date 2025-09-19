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
    public class GetMedicoesByCondominioQuery : IRequest<IEnumerable<MedicaoResponse>>
    {
        public Guid CondominioId { get; set; }

        public GetMedicoesByCondominioQuery(Guid condominioId)
        {
            CondominioId = condominioId;
        }
    }

    // Handler
    public class GetMedicoesByCondominioQueryHandler : IRequestHandler<GetMedicoesByCondominioQuery, IEnumerable<MedicaoResponse>>
    {
        private readonly IMedicaoDapperRepository _medicaoDapperRepository;

        public GetMedicoesByCondominioQueryHandler(IMedicaoDapperRepository medicaoDapperRepository)
        {
            _medicaoDapperRepository = medicaoDapperRepository;
        }

        public async Task<IEnumerable<MedicaoResponse>> Handle(GetMedicoesByCondominioQuery request, CancellationToken cancellationToken)
        {
            var medicoes = await _medicaoDapperRepository.GetMedicoesByCondominio(request.CondominioId);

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
