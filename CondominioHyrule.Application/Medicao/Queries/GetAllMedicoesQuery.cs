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
    public class GetAllMedicoesQuery : IRequest<IEnumerable<MedicaoResponse>>
    {
    }

    // Handler
    public class GetAllMedicoesQueryHandler : IRequestHandler<GetAllMedicoesQuery, IEnumerable<MedicaoResponse>>
    {
        private readonly IMedicaoDapperRepository _medicaoDapperRepository;

        public GetAllMedicoesQueryHandler(IMedicaoDapperRepository medicaoDapperRepository)
        {
            _medicaoDapperRepository = medicaoDapperRepository;
        }

        public async Task<IEnumerable<MedicaoResponse>> Handle(GetAllMedicoesQuery request, CancellationToken cancellationToken)
        {
            var medicoes = await _medicaoDapperRepository.GetAllMedicoes();

            
            return medicoes.Select(f => new MedicaoResponse
            {
                Id = f.Id,
                GasometroId = f.GasometroId,
                FuncionarioId = f.FuncionarioId,
                DataMedicao = f.DataMedicao,
                ValorConsumo = f.ValorConsumo,
                Periodicidade = f.Periodicidade
                
            });
        }
    }
}
