using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using AutoMapper;

namespace ECommerce.Application.Services;

internal sealed class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
{
    public async Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(cancellationToken, p => p.ProductBrand, p => p.ProductType);
        return Result<IReadOnlyList<ProductDto>>.Ok(mapper.Map<IReadOnlyList<ProductDto>>(products));
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(id, cancellationToken, p => p.ProductBrand, p => p.ProductType);
        return product is null
            ? Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product with id {id} was not found."))
            : Result<ProductDto>.Ok(mapper.Map<ProductDto>(product));
    }

    public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken cancellationToken = default)
    {
        var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<BrandDto>>.Ok(mapper.Map<IReadOnlyList<BrandDto>>(brands));
    }

    public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken cancellationToken = default)
    {
        var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<TypeDto>>.Ok(mapper.Map<IReadOnlyList<TypeDto>>(types));
    }
}
