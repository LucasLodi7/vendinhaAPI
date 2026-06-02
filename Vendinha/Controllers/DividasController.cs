using Microsoft.AspNetCore.Mvc;
using Vendinha.Services;

namespace Vendinha.Controllers
{
    [ApiController]
    [Route("api")]
    public class DividasController : ControllerBase
    {
        private DividaService service;

        public DividasController(DividaService service)
        {
            this.service = service;
        }

        [HttpGet("clientes/{clienteId}/dividas")]
        public IActionResult ListarPorCliente(int clienteId)
        {
            var dividas = service.ListarPorCliente(clienteId);
            return Ok(dividas);
        }

        [HttpPost("clientes/{clienteId}/dividas")]
        public IActionResult Criar(int clienteId, CriarDividaRequest request)
        {
            string erro = service.Criar(clienteId, request.Valor);

            if (erro != null)
                return BadRequest(erro);

            return Ok("Dívida criada com sucesso");
        }

        [HttpPatch("dividas/{dividaId}/pagar")]
        public IActionResult Pagar(int dividaId)
        {
            string erro = service.Pagar(dividaId);

            if (erro != null)
                return BadRequest(erro);

            return Ok("Dívida paga com sucesso");
        }

        [HttpDelete("dividas/{dividaId}")]
        public IActionResult Remover(int dividaId)
        {
            string erro = service.Remover(dividaId);

            if (erro != null)
                return NotFound(erro);

            return Ok("Dívida removida com sucesso");
        }
    }

    public class CriarDividaRequest
    {
        public decimal Valor { get; set; }
    }
}
