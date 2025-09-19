using CondominioHyrule.Domain.Abstractions;
using MediatR;

namespace CondominioHyrule.Application.Consumo.Queries
{
    public class GetConsumoByApartamentoQuery : IRequest<decimal>
    {
        public Guid ApartamentoId { get; }
        public DateTime DataInicio { get; }
        public DateTime DataFim { get; }

        public GetConsumoByApartamentoQuery(Guid apartamentoId, DateTime dataInicio, DateTime dataFim)
        {
            ApartamentoId = apartamentoId;
            DataInicio = dataInicio;
            DataFim = dataFim;
        }
    }

    public class GetConsumoByApartamentoQueryHandler : IRequestHandler<GetConsumoByApartamentoQuery, decimal>
    {
        private readonly IConsumoDapperRepository _consumoRepository;

        public GetConsumoByApartamentoQueryHandler(IConsumoDapperRepository consumoRepository)
        {
            _consumoRepository = consumoRepository;
        }

        public async Task<decimal> Handle(GetConsumoByApartamentoQuery request, CancellationToken cancellationToken)
        {
            return await _consumoRepository.GetConsumoByApartamento(request.ApartamentoId, request.DataInicio, request.DataFim);
        }
    }
}
