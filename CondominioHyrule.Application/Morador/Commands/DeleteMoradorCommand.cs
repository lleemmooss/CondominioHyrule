using CondominioHyrule.Application.Morador.Requests;
using CondominioHyrule.Application.Morador.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Morador.Commands
{
    public class DeleteMoradorCommand : DeleteMoradorRequest, IRequest<MoradorResponse>
    {
        public class DeleteMoradorCommandHandler : IRequestHandler<DeleteMoradorCommand, MoradorResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public DeleteMoradorCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<MoradorResponse> Handle(DeleteMoradorCommand command, CancellationToken cancellationToken)
            {
                
                var morador = await _unitOfWork.MoradorRepository.GetMorador(command.Id);
                if (morador == null)
                    throw new InvalidOperationException("Morador não encontrado.");

                
                await _unitOfWork.MoradorRepository.DeleteMorador(morador.Id);
                await _unitOfWork.CommitAsync();

                // Retorna o funcionário deletado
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
}
