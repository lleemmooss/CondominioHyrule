using CondominioHyrule.Application.Torre.Requests;
using CondominioHyrule.Application.Torre.Responses;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Commands
{

    public class CreateTorreCommand : CreateTorreRequest, IRequest<TorreResponse>
    {

        public class CreateTorreCommandHandler
            : IRequestHandler<CreateTorreCommand, TorreResponse>
        {
            private readonly IUnitOfWork _unitOfWork;

            public CreateTorreCommandHandler(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }

            public async Task<TorreResponse> Handle(CreateTorreCommand request, CancellationToken cancellationToken)
            {

                var newTorre = new CondominioHyrule.Domain.Entities.Torre
                {
                    Identificacao = request.Identificacao,
                    CondominioId = request.CondominioId
                };



                await _unitOfWork.TorreRepository.AddTorre(newTorre);
                await _unitOfWork.CommitAsync();

                return new TorreResponse
                {
                    Id = newTorre.Id,
                    Identificacao = newTorre.Identificacao,
                    CondominioId = newTorre.CondominioId,
                    

                };
            }
        }
    }
}
