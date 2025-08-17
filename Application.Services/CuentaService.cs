using Application.Core.Entities;
using Application.Infrastructure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CuentaService
    {
        private readonly UnitOfWork _unitOfWork;

        public CuentaService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Cuenta>> GetAllAsync()
        {
            return await _unitOfWork.Cuentas.GetAllAsync();
        }

        public async Task<Cuenta> GetByIdAsync(int cuentaId)
        {
            return await _unitOfWork.Cuentas.GetByIdAsync(cuentaId);
        }

        public async Task CreateAsync(Cuenta cuenta)
        {
            await _unitOfWork.Cuentas.AddAsync(cuenta);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Cuenta cuenta)
        {
            _unitOfWork.Cuentas.Update(cuenta);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(Cuenta cuenta)
        {
            _unitOfWork.Cuentas.Delete(cuenta);
            await _unitOfWork.SaveAsync();
        }
    }
}
