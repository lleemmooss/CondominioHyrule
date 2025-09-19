using CondominioHyrule.Domain.Abstractions;
using MediatR;

namespace CondominioHyrule.Application.Consumo.Queries
{
    public class GetConsumoByCondominioQuery : IRequest<decimal>
    {
        public Guid CondominioId { get; }
        public DateTime DataInicio { get; }
        public DateTime DataFim { get; }

        public GetConsumoByCondominioQuery(Guid condominioId, DateTime dataInicio, DateTime dataFim)
        {
            CondominioId = condominioId;
            DataInicio = dataInicio;
            DataFim = dataFim;
        }
    }

    public class GetConsumoByCondominioQueryHandler : IRequestHandler<GetConsumoByCondominioQuery, decimal>
    {
        private readonly IConsumoDapperRepository _consumoRepository;

        public GetConsumoByCondominioQueryHandler(IConsumoDapperRepository consumoRepository)
        {
            _consumoRepository = consumoRepository;
        }

        public async Task<decimal> Handle(GetConsumoByCondominioQuery request, CancellationToken cancellationToken)
        {
            return await _consumoRepository.GetConsumoByCondominio(request.CondominioId, request.DataInicio, request.DataFim);
        }
    }
}
