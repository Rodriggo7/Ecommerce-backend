using MiApp.Application.DTOs;
using MiApp.Application.Interfaces;
using MiApp.Application.Services;
using MiApp.Application.Exceptions;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;
using FluentValidation;

namespace MiApp.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(
        IProductRepository repository, 
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _repository = repository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();

        // Mapeo manual de Entidad a DTO
        return products.Select(p => new ProductDto(
            p.Id,
            p.Name,
            p.Description,
            p.Price,
            p.Stock,
            p.CategoryId,
            p.CreatedAt
        ));
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product is null)
            throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CategoryId,
            product.CreatedAt
        );
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new MiApp.Application.Exceptions.ValidationException(validationResult.Errors);
        }

        var product = new Product(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock,
            dto.CategoryId
        );

        await _repository.AddAsync(product);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CategoryId,
            product.CreatedAt
        );
    }

    public async Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductDto dto)
    {
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            throw new MiApp.Application.Exceptions.ValidationException(validationResult.Errors);
        }

        var product = await _repository.GetByIdAsync(id);
        
        if (product is null)
            throw new NotFoundException($"El producto con ID {id} no fue encontrado.");

        product.UpdateDetails(
            dto.Name,
            dto.Description,
            dto.Price,
            dto.Stock,
            dto.CategoryId
        );

        await _repository.UpdateAsync(product);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.CategoryId,
            product.CreatedAt
        );
    }

    public async Task DeleteProductAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);
        
        if (product is null)
            throw new NotFoundException($"El producto con ID {id} no fue encontrado.");
            
        await _repository.DeleteAsync(id);
    }
}
