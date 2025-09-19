using CondominioHyrule.Application.Apartamento.Commands;
using CondominioHyrule.Application.Apartamento.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondominioHyrule.API.Controllers.Apartamento
{
    
    [Route("api/apartamento")]
    [ApiController]
    public class ApartamentoController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public ApartamentoController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("")]

        public async Task<IActionResult> CreateApartamento(CreateApartamentoCommand command)
        {
            var createdApartamento = await _mediator.Send(command);
            return Ok(createdApartamento);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApartamento(Guid id, UpdateApartamentoCommand command)
        {
            command.Id = id;
            var updatedApartamento = await _mediator.Send(command);
            return updatedApartamento != null ? Ok(updatedApartamento) : BadRequest();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApartamento(Guid id, DeleteApartamentoCommand command)
        {
            command.Id = id;
            var deletedApartamento = await _mediator.Send(command);
            return deletedApartamento != null ? Ok(deletedApartamento) : BadRequest();
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllApartamentos()
        {
            var query = new GetAllApartamentoQuery();
            var funcionarios = await _mediator.Send(query);
            return Ok(funcionarios);
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetFuncionarioById(Guid id)
        {
            var query = new GetApartamentoByIdQuery(id);
            var funcionario = await _mediator.Send(query);
            return funcionario != null ? Ok(funcionario) : NotFound("Funcionario não encontrado");
        }

    }
}
