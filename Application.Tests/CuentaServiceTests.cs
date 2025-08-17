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
    public class CuentaServiceTests
    {
        private readonly Mock<UnitOfWork> _mockUnitOfWork;
        private readonly CuentaService _cuentaService;

        public CuentaServiceTests()
        {
            _mockUnitOfWork = new Mock<UnitOfWork>(null);
            _cuentaService = new CuentaService(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task CrearCuenta_Debe_LlamarAddAsync()
        {
            var cuenta = new Cuenta { CuentaId = 1, NumeroCuenta = "123456", SaldoInicial = 100 };

            await _cuentaService.CreateAsync(cuenta);

            _mockUnitOfWork.Verify(u => u.Cuentas.AddAsync(cuenta), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
        }
    }
}
