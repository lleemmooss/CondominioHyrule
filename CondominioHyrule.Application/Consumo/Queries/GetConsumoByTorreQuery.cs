using CondominioHyrule.Domain.Abstractions;
using MediatR;

namespace CondominioHyrule.Application.Consumo.Queries
{
    public class GetConsumoByTorreQuery : IRequest<decimal>
    {
        public Guid TorreId { get; }
        public DateTime DataInicio { get; }
        public DateTime DataFim { get; }

        public GetConsumoByTorreQuery(Guid torreId, DateTime dataInicio, DateTime dataFim)
        {
            TorreId = torreId;
            DataInicio = dataInicio;
            DataFim = dataFim;
        }
    }

    public class GetConsumoByTorreQueryHandler : IRequestHandler<GetConsumoByTorreQuery, decimal>
    {
        private readonly IConsumoDapperRepository _consumoRepository;

        public GetConsumoByTorreQueryHandler(IConsumoDapperRepository consumoRepository)
        {
            _consumoRepository = consumoRepository;
        }

        public async Task<decimal> Handle(GetConsumoByTorreQuery request, CancellationToken cancellationToken)
        {
            return await _consumoRepository.GetConsumoByTorre(request.TorreId, request.DataInicio, request.DataFim);
        }
    }
}
