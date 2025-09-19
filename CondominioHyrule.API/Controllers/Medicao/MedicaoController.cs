using CondominioHyrule.Application.Medicao.Commands;
using CondominioHyrule.Application.Medicao.Queries;
using CondominioHyrule.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondominioHyrule.API.Controllers.Medicao
{
    [Authorize(Roles = "Admin, Commum")]
    [Route("api/medicao")]
    [ApiController]
    public class MedicaoController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public MedicaoController(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateMedicao(CreateMedicaoCommand command)
        {
            var createdMedicao = await _mediator.Send(command);
            return Ok(createdMedicao);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicao(Guid id, UpdateMedicaoCommand command)
        {
            command.Id = id;
            var updatedMedicao = await _mediator.Send(command);
            return updatedMedicao != null ? Ok(updatedMedicao) : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicao(Guid id, DeleteMedicaoCommand command)
        {
            command.Id = id;
            var deletedMedicao = await _mediator.Send(command);
            return deletedMedicao != null ? Ok(deletedMedicao) : BadRequest();
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllMedicoes()
        {
            var query = new GetAllMedicoesQuery();
            var medicoes = await _mediator.Send(query);
            return Ok(medicoes);
        }

        [HttpGet("by-id/{id}")]
        public async Task<IActionResult> GetMedicaoById(Guid id)
        {
            var query = new GetMedicaoByIdQuery(id);
            var medicao = await _mediator.Send(query);
            return medicao != null ? Ok(medicao) : NotFound("Medição não encontrada");
        }

        
        [HttpGet("by-apartamento/{apartamentoId}")]
        public async Task<IActionResult> GetMedicoesByApartamento(Guid apartamentoId)
        {
            var query = new GetMedicoesByApartamentoQuery(apartamentoId);
            var medicoes = await _mediator.Send(query);
            return medicoes != null && medicoes.Any() ? Ok(medicoes) : NotFound("Nenhuma medição encontrada para este apartamento");
        }

        [HttpGet("by-torre/{torreId}")]
        public async Task<IActionResult> GetMedicoesByTorre(Guid torreId)
        {
            var query = new GetMedicoesByTorreQuery(torreId);
            var medicoes = await _mediator.Send(query);
            return medicoes != null && medicoes.Any() ? Ok(medicoes) : NotFound("Nenhuma medição encontrada para esta torre");
        }

        [HttpGet("by-condominio/{condominioId}")]
        public async Task<IActionResult> GetMedicoesByCondominio(Guid condominioId)
        {
            var query = new GetMedicoesByCondominioQuery(condominioId);
            var medicoes = await _mediator.Send(query);
            return medicoes != null && medicoes.Any() ? Ok(medicoes) : NotFound("Nenhuma medição encontrada para este condomínio");
        }
    }
}
