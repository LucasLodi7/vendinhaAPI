using Microsoft.AspNetCore.Mvc;
using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private ClienteService service;

        public ClientesController(ClienteService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult Listar(string busca = "", int pagina = 1)
        {
            var clientes = service.Listar(busca, pagina);
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var cliente = service.BuscarPorId(id);

            if (cliente == null)
                return NotFound("Cliente não encontrado");

            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult Criar(Cliente cliente)
        {
            string erro = service.Criar(cliente);

            if (erro != null)
                return BadRequest(erro);

            return Ok(cliente);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Cliente dados)
        {
            string erro = service.Atualizar(id, dados);

            if (erro != null)
                return BadRequest(erro);

            return Ok(service.BuscarPorId(id));
        }

        [HttpDelete("{id}")]
        public IActionResult Remover(int id)
        {
            bool removeu = service.Remover(id);

            if (!removeu)
                return NotFound("Cliente não encontrado");

            return Ok("Cliente removido com sucesso");
        }
    }
}
