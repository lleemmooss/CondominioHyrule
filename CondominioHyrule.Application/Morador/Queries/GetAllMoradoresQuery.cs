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
    public class GetAllMoradoresQuery : IRequest<IEnumerable<MoradorResponse>>
    {
    }

    // Handler
    public class GetAllMoradoresQueryHandler : IRequestHandler<GetAllMoradoresQuery, IEnumerable<MoradorResponse>>
    {
        private readonly IMoradorDapperRepository _moradorDapperRepository;

        public GetAllMoradoresQueryHandler(IMoradorDapperRepository moradorDapperRepository)
        {
            _moradorDapperRepository = moradorDapperRepository;
        }

        public async Task<IEnumerable<MoradorResponse>> Handle(GetAllMoradoresQuery request, CancellationToken cancellationToken)
        {
            var moradores = await _moradorDapperRepository.GetAllMoradores();

            // Mapear para FuncionarioResponse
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
