using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Interfaces;
using ProductManagementSystem.Domain.Entities;


namespace ProductManagementSystem.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
   

        public ProductService(
            IProductRepository repository,
            IUnitOfWork unitOfWork)
           
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
           
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
           
            var products = await _repository.GetAllAsync();

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                ProductName = p.ProductName,
                CreatedBy = p.CreatedBy,
                CreatedOn = p.CreatedOn
            });
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductDto
            {
                Id = product.Id,
                ProductName = product.ProductName,
                CreatedBy = product.CreatedBy,
                CreatedOn = product.CreatedOn
            };
        }

        public async Task<int> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                CreatedBy = dto.CreatedBy,
                CreatedOn = DateTime.UtcNow
            };

            await _repository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
        

            return product.Id;
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found.");

            product.ProductName = dto.ProductName;
            product.ModifiedBy = dto.ModifiedBy;
            product.ModifiedOn = DateTime.UtcNow;

            _repository.Update(product);
            await _unitOfWork.SaveChangesAsync();
            
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found.");

            _repository.Delete(product);
            await _unitOfWork.SaveChangesAsync();
          
        }
    }
}