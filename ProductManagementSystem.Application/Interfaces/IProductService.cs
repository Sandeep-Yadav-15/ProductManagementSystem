using ProductManagementSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();

        Task<ProductDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateProductDto dto);
        Task UpdateAsync(int id, UpdateProductDto dto);
        Task DeleteAsync(int id);




    }
}
