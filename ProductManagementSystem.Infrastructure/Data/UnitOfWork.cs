using ProductManagementSystem.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Infrastructure.Data
{
   public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        { 
            _context = context;
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
