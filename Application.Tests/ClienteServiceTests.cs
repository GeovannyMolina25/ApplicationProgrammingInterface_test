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
        public class ClienteServiceTests
        {
            private readonly Mock<UnitOfWork> _mockUnitOfWork;
            private readonly ClienteService _clienteService;

            public ClienteServiceTests()
            {
                _mockUnitOfWork = new Mock<UnitOfWork>(null); 
                _clienteService = new ClienteService(_mockUnitOfWork.Object);
            }

            [Fact]
            public async Task CrearCliente_Debe_LlamarAddAsync()
            {
                var cliente = new Cliente { ClienteId = 1, Contrasena = "123", Estado = "Activo" };

                await _clienteService.CreateAsync(cliente);

                _mockUnitOfWork.Verify(u => u.Clientes.AddAsync(cliente), Times.Once);
                _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
            }

            [Fact]
            public async Task ObtenerTodosLosClientes_NoDebeSerNull()
            {
                var lista = await _clienteService.GetAllAsync();
                Assert.NotNull(lista);
            }
        }
}
