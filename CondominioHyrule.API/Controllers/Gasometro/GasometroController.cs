using CondominioHyrule.Application.Gasometro.Commands;
using CondominioHyrule.Application.Gasometro.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondominioHyrule.API.Controllers.Gasometro
{
    
    [Route("api/gasometro")]
    [ApiController]
    public class GasometroController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public GasometroController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("")]

        public async Task<IActionResult> CreateGasometro(CreateGasometroCommand command)
        {
            var createdGasometro = await _mediator.Send(command);
            return Ok(createdGasometro);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGasometro(Guid id, DeleteGasometroCommand command)
        {
            command.Id = id;
            var deletedGasometro = await _mediator.Send(command);
            return deletedGasometro != null ? Ok(deletedGasometro) : BadRequest();
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllGasometros()
        {
            var query = new GetAllGasometrosQuery();
            var gasometros = await _mediator.Send(query);
            return Ok(gasometros);
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetGasometroById(Guid id)
        {
            var query = new GetGasometroByIdQuery(id);
            var gasometro = await _mediator.Send(query);
            return gasometro != null ? Ok(gasometro) : NotFound("Funcionario não encontrado");
        }

        
    }
}
