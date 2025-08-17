using Application.Core.Entities;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Application.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasController : ControllerBase
    {
        private readonly CuentaService _cuentaService;

        public CuentasController(CuentaService cuentaService)
        {
            _cuentaService = cuentaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cuentas = await _cuentaService.GetAllAsync();
            return Ok(cuentas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cuenta = await _cuentaService.GetByIdAsync(id);
            if (cuenta == null) return NotFound();
            return Ok(cuenta);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Cuenta cuenta)
        {
            await _cuentaService.CreateAsync(cuenta);
            return CreatedAtAction(nameof(GetById), new { id = cuenta.CuentaId }, cuenta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Cuenta cuenta)
        {
            if (id != cuenta.CuentaId) return BadRequest();
            await _cuentaService.UpdateAsync(cuenta);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cuenta = await _cuentaService.GetByIdAsync(id);
            if (cuenta == null) return NotFound();
            await _cuentaService.DeleteAsync(cuenta);
            return NoContent();
        }
    }
}
