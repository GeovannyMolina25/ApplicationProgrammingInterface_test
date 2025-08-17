using Application.Core.Entities;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Application.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientosController : ControllerBase
    {
        private readonly MovimientoService _movimientoService;

        public MovimientosController(MovimientoService movimientoService)
        {
            _movimientoService = movimientoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var movimientos = await _movimientoService.GetAllAsync();
            return Ok(movimientos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movimiento = await _movimientoService.GetByIdAsync(id);
            if (movimiento == null) return NotFound();
            return Ok(movimiento);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Movimiento movimiento)
        {
            try
            {
                await _movimientoService.RegistrarMovimientoAsync(movimiento);
                return CreatedAtAction(nameof(GetById), new { id = movimiento.MovimientoId }, movimiento);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
