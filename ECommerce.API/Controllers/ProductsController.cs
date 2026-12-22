using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllProducts(CancellationToken cancellationToken)
    {
        var result = await productService.GetAllProductsAsync(cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<ProductDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(int id, CancellationToken cancellationToken)
    {
        var result = await productService.GetProductByIdAsync(id, cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("brands")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<BrandDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllBrands(CancellationToken cancellationToken)
    {
        var result = await productService.GetAllBrandsAsync(cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("types")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTypes(CancellationToken cancellationToken)
    {
        var result = await productService.GetAllTypesAsync(cancellationToken);
        return ToActionResult(result);
    }

    private IActionResult ToActionResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Ok(result);
        var error = result.Errors.FirstOrDefault() ?? Error.Failure();
        var statusCode = error.ErrorType switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.UnAuthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
        return StatusCode(statusCode, result);
    }
}
