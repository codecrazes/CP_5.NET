using GestaoEventos.Models;
using GestaoEventos.Models;
using GestaoEventos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEventosCulturais.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EventoController : ControllerBase
    {
        private readonly EventoService _eventoService;

        public EventoController(EventoService eventoService)
        {
            _eventoService = eventoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _eventoService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var evento = await _eventoService.GetByIdAsync(id);
            if (evento == null) return NotFound();
            return Ok(evento);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Evento evento)
        {
            await _eventoService.CreateAsync(evento);
            return CreatedAtAction(nameof(GetById), new { id = evento.Id }, evento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Evento evento)
        {
            var existing = await _eventoService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            evento.Id = id;
            await _eventoService.UpdateAsync(id, evento);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _eventoService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _eventoService.DeleteAsync(id);
            return NoContent();
        }
    }
}
