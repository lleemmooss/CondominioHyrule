using CondominioHyrule.Application.Morador.Commands;
using CondominioHyrule.Application.Morador.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondominioHyrule.API.Controllers.Morador
{
    [Authorize(Roles = "Admin")]
    [Route("api/morador")]
    [ApiController]
    public class MoradorController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public MoradorController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("")]

        public async Task<IActionResult> CreateMorador(CreateMoradorCommand command)
        {
            var createdMorador = await _mediator.Send(command);
            return Ok(createdMorador);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMorador(Guid id, UpdateMoradorCommand command)
        {
            command.Id = id;
            var updatedMorador = await _mediator.Send(command);
            return updatedMorador != null ? Ok(updatedMorador) : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMorador(Guid id, DeleteMoradorCommand command)
        {
            command.Id = id;
            var deletedMorador = await _mediator.Send(command);
            return deletedMorador != null ? Ok(deletedMorador) : BadRequest();
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllMoradores()
        {
            var query = new GetAllMoradoresQuery();
            var moradores = await _mediator.Send(query);
            return Ok(moradores);
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetMoradorById(Guid id)
        {
            var query = new GetMoradorByIdQuery(id);
            var morador = await _mediator.Send(query);
            return morador != null ? Ok(morador) : NotFound("Funcionario não encontrado");
        }

        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetMoradoresByName(string name)
        {
            var query = new GetMoradorByNameQuery(name);
            var moradores = await _mediator.Send(query);

            if (moradores == null || !moradores.Any())
                return NotFound("Nenhum funcionário encontrado");

            return Ok(moradores);
        }

    }
}
