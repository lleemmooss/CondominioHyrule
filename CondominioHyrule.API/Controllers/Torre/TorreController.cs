using CondominioHyrule.Application.Torre.Commands;
using CondominioHyrule.Application.Torre.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CondominioHyrule.API.Controllers.Torre
{
    
    [Route("api/torre")]
    [ApiController]
    public class TorreController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public TorreController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("")]

        public async Task<IActionResult> CreateTorre(CreateTorreCommand command)
        {
            var createdTorre = await _mediator.Send(command);
            return Ok(createdTorre);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTorre(Guid id, UpdateTorreCommand command)
        {
            command.Id = id;
            var updatedTorre = await _mediator.Send(command);
            return updatedTorre != null ? Ok(updatedTorre) : BadRequest();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTorre(Guid id, DeleteTorreCommand command)
        {
            command.Id = id;
            var deletedTorre = await _mediator.Send(command);
            return deletedTorre != null ? Ok(deletedTorre) : BadRequest();
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllTorres()
        {
            var query = new GetAllTorresQuery();
            var torres = await _mediator.Send(query);
            return Ok(torres);
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetTorreById(Guid id)
        {
            var query = new GetTorreByIdQuery(id);
            var torre = await _mediator.Send(query);
            return torre != null ? Ok(torre) : NotFound("Torre não encontrado");
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("by-identificacao/{identificacao}")]
        public async Task<IActionResult> GetTorresByName(string identificacao)
        {
            var query = new GetTorreByIdentificacaoQuery(identificacao);
            var torres = await _mediator.Send(query);

            if (torres == null || !torres.Any())
                return NotFound("Nenhuma torre encontrado");

            return Ok(torres);
        }

    }
}

