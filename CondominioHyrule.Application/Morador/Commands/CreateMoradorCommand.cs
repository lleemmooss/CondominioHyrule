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
    public class CreateMoradorCommand : CreateMoradorRequest, IRequest<MoradorResponse>
    {

        public class CreateMoradorCommandHandler
            : IRequestHandler<CreateMoradorCommand, MoradorResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public CreateMoradorCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<MoradorResponse> Handle(CreateMoradorCommand request, CancellationToken cancellationToken)
            {

                var newMorador = new CondominioHyrule.Domain.Entities.Morador
                {
                    Nome = request.Nome,
                    CPF = request.CPF,
                    Email = request.Email,
                    Telefone = request.Telefone,
                    TipoMorador = request.TipoMorador,
                    ApartamentoId = request.ApartamentoId,
                    Ativo = request.Ativo,
                    DataEntrada =  request.DataEntrada,
                    DataSaida = request.DataSaida                    

                };

                await _unitOfWork.MoradorRepository.AddMorador(newMorador);
                await _unitOfWork.CommitAsync();

                return new MoradorResponse
                {
                    Id = newMorador.Id,
                    Nome = newMorador.Nome,
                    CPF = newMorador.CPF,
                    Email = newMorador.Email,
                    Telefone = newMorador.Telefone,
                    TipoMorador = newMorador.TipoMorador,
                    ApartamentoId = newMorador.ApartamentoId,
                    Ativo = newMorador.Ativo,
                    DataEntrada = newMorador.DataEntrada,
                    DataSaida = newMorador.DataSaida

                };
            }
        }
    }
}
