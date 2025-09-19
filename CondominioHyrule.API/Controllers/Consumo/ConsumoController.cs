using CondominioHyrule.Application.Consumo.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CondominioHyrule.API.Controllers
{
    [Route("api/consumos")]
    [ApiController]
    public class ConsumoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConsumoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("apartamento/{apartamentoId}")]
        public async Task<IActionResult> GetConsumoByApartamento(Guid apartamentoId, [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            var query = new GetConsumoByApartamentoQuery(apartamentoId, dataInicio, dataFim);
            var consumo = await _mediator.Send(query);
            return Ok(new { ApartamentoId = apartamentoId, Consumo = consumo, DataInicio = dataInicio, DataFim = dataFim });
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("torre/{torreId}")]
        public async Task<IActionResult> GetConsumoByTorre(Guid torreId, [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            var query = new GetConsumoByTorreQuery(torreId, dataInicio, dataFim);
            var consumo = await _mediator.Send(query);
            return Ok(new { TorreId = torreId, Consumo = consumo, DataInicio = dataInicio, DataFim = dataFim });
        }

        [Authorize(Roles = "Admin, Commum")]
        [HttpGet("condominio/{condominioId}")]
        public async Task<IActionResult> GetConsumoByCondominio(Guid condominioId, [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
        {
            var query = new GetConsumoByCondominioQuery(condominioId, dataInicio, dataFim);
            var consumo = await _mediator.Send(query);
            return Ok(new { CondominioId = condominioId, Consumo = consumo, DataInicio = dataInicio, DataFim = dataFim });
        }
    }
}
