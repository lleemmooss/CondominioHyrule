
using CondominioHyrule.Application.Funcionario.Commands;
using CondominioHyrule.Application.Funcionario.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondominioHyrule.API.Controllers.Funcionario
{
    [Authorize(Roles = "Admin")]
    [Route("api/funcionario")]
    [ApiController]
    public class FuncionarioController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public FuncionarioController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("")]

        public async Task<IActionResult> CreateFuncionario(CreateFuncionarioCommand command)
        {
            var createdFuncionario = await _mediator.Send(command);
            return Ok(createdFuncionario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFuncionario(Guid id, UpdateFuncionarioCommand command)
        {
            command.Id = id;
            var updatedFuncionario = await _mediator.Send(command);
            return updatedFuncionario != null ? Ok(updatedFuncionario) : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncionario(Guid id, DeleteFuncionarioCommand command)
        {
            command.Request.Id = id;
            var deletedFuncionario = await _mediator.Send(command);
            return deletedFuncionario != null ? Ok(deletedFuncionario) : BadRequest();
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllFuncionarios()
        {
            var query = new GetAllCondominiosQuery();
            var funcionarios = await _mediator.Send(query);
            return Ok(funcionarios);
        }
        
        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetFuncionarioById(Guid id)
        {
            var query = new GetFuncionarioByIdQuery(id);
            var funcionario = await _mediator.Send(query);
            return funcionario != null ? Ok(funcionario) : NotFound("Funcionario não encontrado");
        }

        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetFuncionariosByName(string name)
        {
            var query = new GetFuncionarioByNameQuery(name);
            var funcionarios = await _mediator.Send(query);

            if (funcionarios == null || !funcionarios.Any())
                return NotFound("Nenhum funcionário encontrado");

            return Ok(funcionarios);
        }

    }
}
