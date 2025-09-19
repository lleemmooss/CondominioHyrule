using CondominioHyrule.Application.Morador.Requests;
using CondominioHyrule.Application.Morador.Responses;
using CondominioHyrule.Application.Torre.Commands;
using CondominioHyrule.Application.Torre.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Morador.Commands
{
    public class UpdateMoradorCommand : UpdateMoradorRequest, IRequest<MoradorResponse>
    {
        public class UpdateMoradorCommandHandler : IRequestHandler<UpdateMoradorCommand, MoradorResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public UpdateMoradorCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<MoradorResponse> Handle(UpdateMoradorCommand request, CancellationToken cancellationToken)
            {
                var morador = await _unitOfWork.MoradorRepository.GetMorador(request.Id);
                if (morador == null)
                    throw new InvalidOperationException("Morador não encontrado");


                // Atualiza campos exceto a senha
                morador.Id = request.Id;
                morador.Nome = request.Nome;
                morador.CPF = request.CPF;
                morador.Email = request.Email;
                morador.Telefone = request.Telefone;
                morador.TipoMorador = request.TipoMorador;
                morador.ApartamentoId = request.ApartamentoId;
                morador.Ativo = request.Ativo;
                morador.DataEntrada = request.DataEntrada;
                morador.DataSaida = request.DataSaida;



                await _unitOfWork.MoradorRepository.UpdateMorador(morador);
                await _unitOfWork.CommitAsync();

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
                    DataEntrada =  morador.DataEntrada,
                    DataSaida = morador.DataSaida

                };
            }
        }
    }
}
