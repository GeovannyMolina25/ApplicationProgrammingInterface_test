using Application.Core.Entities;
using Application.Infrastructure.UnitOfWork;
using Application.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tests
{
    public class MovimientoServiceTests
    {
        private readonly Mock<UnitOfWork> _mockUnitOfWork;
        private readonly MovimientoService _movimientoService;

        public MovimientoServiceTests()
        {
            _mockUnitOfWork = new Mock<UnitOfWork>(null);
            _movimientoService = new MovimientoService(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task RegistrarMovimiento_SaldoInsuficiente_DebeLanzarExcepcion()
        {
            var movimiento = new Movimiento { MovimientoId = 1, Valor = -500, CuentaId = 1 };

            _mockUnitOfWork.Setup(u => u.Cuentas.GetByIdAsync(1)).ReturnsAsync(new Cuenta { CuentaId = 1, SaldoInicial = 100 });

            await Assert.ThrowsAsync<Exception>(() => _movimientoService.RegistrarMovimientoAsync(movimiento));
        }
    }
}
