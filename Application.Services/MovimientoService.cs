using Application.Core.Entities;
using Application.Infrastructure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class MovimientoService
    {
        private readonly UnitOfWork _unitOfWork;

        public MovimientoService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Movimiento>> GetAllAsync()
        {
            return await _unitOfWork.Movimientos.GetAllAsync();
        }

        public async Task<Movimiento> GetByIdAsync(int movimientoId)
        {
            return await _unitOfWork.Movimientos.GetByIdAsync(movimientoId);
        }

        public async Task RegistrarMovimientoAsync(Movimiento movimiento)
        {
            // Obtener la cuenta
            var cuenta = await _unitOfWork.Cuentas.GetByIdAsync(movimiento.CuentaId);
            if (cuenta == null)
                throw new Exception("Cuenta no encontrada");

            // Validar saldo disponible
            if (movimiento.Valor < 0 && cuenta.SaldoInicial + movimiento.Valor < 0)
                throw new Exception("Saldo no disponible");

            // Actualizar saldo
            cuenta.SaldoInicial += movimiento.Valor;

            // Guardar movimiento
            await _unitOfWork.Movimientos.AddAsync(movimiento);
            _unitOfWork.Cuentas.Update(cuenta);

            await _unitOfWork.SaveAsync();
        }
    }
}
