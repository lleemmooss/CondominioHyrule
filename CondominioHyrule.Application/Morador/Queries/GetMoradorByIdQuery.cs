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
    public class GetMoradorByIdQuery : IRequest<MoradorResponse>
    {
        public Guid Id { get; set; }

        public GetMoradorByIdQuery(Guid id)
        {
            Id = id;
        }
    }

    // Handler
    public class GetMoradorByIdQueryHandler : IRequestHandler<GetMoradorByIdQuery, MoradorResponse>
    {
        private readonly IMoradorDapperRepository _moradorDapperRepository;

        public GetMoradorByIdQueryHandler(IMoradorDapperRepository moradorDapperRepository)
        {
            _moradorDapperRepository = moradorDapperRepository;
        }

        public async Task<MoradorResponse> Handle(GetMoradorByIdQuery request, CancellationToken cancellationToken)
        {
            var morador = await _moradorDapperRepository.GetMoradorById(request.Id);
            if (morador == null) return null;

            return new MoradorResponse
            {
                Id = morador.Id,
                Nome = morador.Nome,
                CPF = morador.CPF,
                Email = morador.Email,
                Telefone = morador.Telefone,
                TipoMorador = morador.TipoMorador,
                ApartamentoId = morador.ApartamentoId,
                Ativo = morador.Ativo,
                DataEntrada = morador.DataEntrada,
                DataSaida = morador.DataSaida
            };
        }
    }
}
