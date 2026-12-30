using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VentasApi.Models.DTOS.ClienteDTO;
using VentasApi.Operations;
using VentasApi.Services.IServices;

namespace VentasApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteServices _ClientService;

        public ClienteController(IClienteServices ClientService)
        {
            _ClientService = ClientService;
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<ClienteDTO>>> GetAll()
        {
            var resultado = await _ClientService.GetAll();

            if(!resultado.IsSuccess)
                return BadRequest(resultado.Message);
            
            return Ok(resultado.Data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteDTO>> GetById(int id)
        {
            var resultado = await _ClientService.GetById(id);

            if(!resultado.IsSuccess)
                return NotFound(resultado.Message);

            return Ok(resultado.Data);
        }

        [HttpPost]
        public async Task<ActionResult<ClienteDTO>> Add(CrearClienteDTO dTO)
        {
            var resultado = await _ClientService.Add(dTO);

            if(!resultado.IsSuccess)
                return BadRequest(resultado.Message);
            
            return CreatedAtAction(nameof(GetById), new {id = resultado.Data!.ID}, resultado.Data);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ClienteDTO>> Update(int id, UpdateClienteDTO dTO)
        {
            var resultado = await _ClientService.Update(id, dTO);

            if(!resultado.IsSuccess)
                return NotFound(resultado.Message);

            return Ok(resultado.Data);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<ClienteDTO>> Patch(int id, PatchClienteDTO dTO)
        {
            
            var resultado = await _ClientService.Patch(id, dTO);

            if(!resultado.IsSuccess)
                return NotFound(resultado.Message);
            
            return Ok(resultado.Data);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ClienteDTO>> Delete(int id)
        {
            var resultado = await _ClientService.Delete(id);

            if(!resultado.IsSuccess)
                return BadRequest(resultado.Message);
            
            return Ok(resultado.Data);
        }

    }
}
