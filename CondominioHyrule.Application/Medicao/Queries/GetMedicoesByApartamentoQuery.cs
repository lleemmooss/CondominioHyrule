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
    public class GetMedicoesByApartamentoQuery : IRequest<IEnumerable<MedicaoResponse>>
    {
        public Guid ApartamentoId { get; set; }

        public GetMedicoesByApartamentoQuery(Guid apartamentoId)
        {
            ApartamentoId = apartamentoId;
        }
    }

    // Handler
    public class GetMedicoesByApartamentoQueryHandler : IRequestHandler<GetMedicoesByApartamentoQuery, IEnumerable<MedicaoResponse>>
    {
        private readonly IMedicaoDapperRepository _medicaoDapperRepository;

        public GetMedicoesByApartamentoQueryHandler(IMedicaoDapperRepository medicaoDapperRepository)
        {
            _medicaoDapperRepository = medicaoDapperRepository;
        }

        public async Task<IEnumerable<MedicaoResponse>> Handle(GetMedicoesByApartamentoQuery request, CancellationToken cancellationToken)
        {
            var medicoes = await _medicaoDapperRepository.GetMedicoesByApartamento(request.ApartamentoId);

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
