using Application.Core.Entities;
using Application.Core.Interfaces;
using Application.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Infrastructure.UnitOfWork
{
    public class UnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Cliente> Clientes { get; }
        public IGenericRepository<Cuenta> Cuentas { get; }
        public IGenericRepository<Movimiento> Movimientos { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Clientes = new GenericRepository<Cliente>(_context);
            Cuentas = new GenericRepository<Cuenta>(_context);
            Movimientos = new GenericRepository<Movimiento>(_context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
