using FluentAssertions;
using Moq;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Interfaces;
using ProductManagementSystem.Application.Services;
using ProductManagementSystem.Domain.Entities;
using System.Timers;

namespace ProductManagementSystem.Application.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repositoryMock = new Mock<IProductRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            _service = new ProductService(
                _repositoryMock.Object,
                _unitOfWorkMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnProducts()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    ProductName = "Laptop",
                    CreatedBy = "Sandeep",
                    CreatedOn = DateTime.UtcNow
                }
            };

            _repositoryMock
                .Setup(x => x.GetAllAsync())
                .ReturnsAsync(products);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            result.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "Sandeep",
                CreatedOn = DateTime.UtcNow
            };

            _repositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            var result = await _service.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result!.ProductName.Should().Be("Laptop");
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateProduct()
        {
            // Arrange
            var dto = new CreateProductDto
            {
                ProductName = "Laptop",
                CreatedBy = "Sandeep"
            };

            // Act
            await _service.CreateAsync(dto);

            // Assert
            _repositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Product>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteProduct()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop"
            };

            _repositoryMock
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            await _service.DeleteAsync(1);

            // Assert
            _repositoryMock.Verify(
                x => x.Delete(It.IsAny<Product>()),
                Times.Once);
        }
    }
}