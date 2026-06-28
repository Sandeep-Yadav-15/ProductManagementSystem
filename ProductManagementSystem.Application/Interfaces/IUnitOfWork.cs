using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.Interfaces
{
   public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}
