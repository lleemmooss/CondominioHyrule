using CondominioHyrule.Application.Torre.Requests;
using CondominioHyrule.Application.Torre.Responses;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Commands
{
    public class UpdateTorreCommand : UpdateTorreRequest, IRequest<TorreResponse>
    {
        public class UpdateTorreCommandHandler : IRequestHandler<UpdateTorreCommand, TorreResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public UpdateTorreCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<TorreResponse> Handle(UpdateTorreCommand request, CancellationToken cancellationToken)
            {
                var torre = await _unitOfWork.TorreRepository.GetTorre(request.Id);
                if (torre == null)
                    throw new InvalidOperationException("Torre não encontrada");


                // Atualiza campos exceto a senha
                torre.Id = request.Id;
                torre.Identificacao = request.Identificacao;
                torre.CondominioId = request.CondominioId;

                await _unitOfWork.TorreRepository.UpdateTorre(torre);
                await _unitOfWork.CommitAsync();

                return new TorreResponse
                {
                    Id = torre.Id,
                    Identificacao = torre.Identificacao,
                    CondominioId = torre.CondominioId,
                };
            }
        }
    }

}
