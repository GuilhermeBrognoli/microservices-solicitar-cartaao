using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContaBancaria.DTO;
using ContaBancaria.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace ContaBancaria.Controllers
{
    [ApiController]
    [Route("api/cartoes")]
    public class CartoesController : ControllerBase
    {
        private readonly ServCartoes _servCartoes;

        public CartoesController()
        {
            _servCartoes = new ServCartoes();
        }

        [HttpPost("solicitar")]
        public IActionResult Solicitar([FromBody] SolicitarCartaoDTO dto)
        {
            try
            {
                var cartao = _servCartoes.SolicitarCartao(dto);
                return Ok(cartao);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_servCartoes.Listar());
        }

        [HttpGet("{id}")]
        public IActionResult Consultar(int id)
        {
            try
            {
                return Ok(_servCartoes.Consultar(id));
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}/bloquear")]
        public IActionResult Bloquear(int id)
        {
            try
            {
                _servCartoes.Bloquear(id);
                return Ok("Cartão bloqueado com sucesso.");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}/desbloquear")]
        public IActionResult Desbloquear(int id)
        {
            try
            {
                _servCartoes.Desbloquear(id);
                return Ok("Cartão desbloqueado com sucesso.");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
