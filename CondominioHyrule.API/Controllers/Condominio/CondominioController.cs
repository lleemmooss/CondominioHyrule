using CondominioHyrule.Application.Condominio.Commands;
using CondominioHyrule.Application.Condominio.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CondominioHyrule.API.Controllers.Condominio
{
    
    [Route("api/condominio")]
    [ApiController]
    public class CondominioController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public CondominioController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("")]

        public async Task<IActionResult> CreateCondominio(CreateCondominioCommand command)
        {
            var createdCondominio = await _mediator.Send(command);
            return Ok(createdCondominio);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCondominio(Guid id, UpdateCondominioCommand command)
        {
            command.Id = id;
            var updatedCondominio = await _mediator.Send(command);
            return updatedCondominio != null ? Ok(updatedCondominio) : BadRequest();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCondominio(Guid id, DeleteCondominioCommand command)
        {
            command.Id = id;
            var deletedCondominio = await _mediator.Send(command);
            return deletedCondominio != null ? Ok(deletedCondominio) : BadRequest();
        }


        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCondominios()
        {
            var query = new GetAllCondominiosQuery();
            var condominios = await _mediator.Send(query);
            return Ok(condominios);
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetCondominioById(Guid id)
        {
            var query = new GetCondominioByIdQuery(id);
            var condominio = await _mediator.Send(query);
            return condominio != null ? Ok(condominio) : NotFound("Condominio não encontrado");
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetCondominiosByName(string name)
        {
            var query = new GetCondominioByNameQuery(name);
            var condominios = await _mediator.Send(query);

            if (condominios == null || !condominios.Any())
                return NotFound("Nenhum condominio encontrado");

            return Ok(condominios);
        }

    }
}
