using Application.Core.Entities;
using Application.Infrastructure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ClienteService
    {
        private readonly UnitOfWork _unitOfWork;

        public ClienteService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            return await _unitOfWork.Clientes.GetAllAsync();
        }

        public async Task<Cliente> GetByIdAsync(int id)
        {
            return await _unitOfWork.Clientes.GetByIdAsync(id);
        }

        public async Task CreateAsync(Cliente cliente)
        {
            await _unitOfWork.Clientes.AddAsync(cliente);
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Cliente cliente)
        {
            _unitOfWork.Clientes.Update(cliente);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(Cliente cliente)
        {
            _unitOfWork.Clientes.Delete(cliente);
            await _unitOfWork.SaveAsync();
        }
    }
}
