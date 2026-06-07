namespace SampleApi.Services;

using SampleApi.DTOs;
using SampleApi.Models;

public class ProductService : IProductService
{
    private readonly ILogger<ProductService> _logger;
    private readonly List<Product> _products = new();

    public ProductService(ILogger<ProductService> logger)
    {
        _logger = logger;
        _products.Add(new Product(1, "Sample Product", 99.99m));
    }

    public Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var dtos = _products.Select(p => new ProductDto(p.Id, p.Name, p.Price));
        return Task.FromResult<IEnumerable<ProductDto>>(dtos);
    }

    public Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var p = _products.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(p is null ? null : new ProductDto(p.Id, p.Name, p.Price));
    }

    public Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken)
    {
        var id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
        var product = new Product(id, dto.Name, dto.Price);
        _products.Add(product);
        var result = new ProductDto(product.Id, product.Name, product.Price);
        _logger.LogInformation("Created product {Id}", product.Id);
        return Task.FromResult(result);
    }
}