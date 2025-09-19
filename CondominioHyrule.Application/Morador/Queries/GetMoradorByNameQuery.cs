using CondominioHyrule.Application.Morador.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Morador.Queries
{
    // Query/Request
    public class GetMoradorByNameQuery : IRequest<IEnumerable<MoradorResponse>>
    {
        public string Name { get; set; }

        public GetMoradorByNameQuery(string name)
        {
            Name = name;
        }
    }

    // Handler
    public class GetMoradorByNameQueryHandler
        : IRequestHandler<GetMoradorByNameQuery, IEnumerable<MoradorResponse>>
    {
        private readonly IMoradorDapperRepository _moradorDapperRepository;

        public GetMoradorByNameQueryHandler(IMoradorDapperRepository moradorDapperRepository)
        {
            _moradorDapperRepository = moradorDapperRepository;
        }

        public async Task<IEnumerable<MoradorResponse>> Handle(GetMoradorByNameQuery request, CancellationToken cancellationToken)
        {
            var moradores = await _moradorDapperRepository.GetMoradoresByName(request.Name);

            if (moradores == null || !moradores.Any())
                return Enumerable.Empty<MoradorResponse>();

            return moradores.Select(f => new MoradorResponse
            {
                Id = f.Id,
                Nome = f.Nome,
                CPF = f.CPF,
                Email = f.Email,
                Telefone = f.Telefone,
                TipoMorador = f.TipoMorador,
                ApartamentoId = f.ApartamentoId,
                Ativo = f.Ativo,
                DataEntrada = f.DataEntrada,
                DataSaida = f.DataSaida
            });
        }
    }
}
