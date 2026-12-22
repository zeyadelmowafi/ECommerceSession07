using System.Security.Claims;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Result<IReadOnlyList<OrderToReturnDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrdersForUser(CancellationToken cancellationToken) =>
        ToActionResult(await orderService.GetAllOrdersForUserAsync(GetEmail(), cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<OrderToReturnDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<OrderToReturnDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(Guid id, CancellationToken cancellationToken) =>
        ToActionResult(await orderService.GetOrderByIdAndEmailForUserAsync(id, GetEmail(), cancellationToken));

    [HttpGet("deliveryMethods")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<DeliveryMethodDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDeliveryMethods(CancellationToken cancellationToken) =>
        ToActionResult(await orderService.GetDeliveryMethodsAsync(cancellationToken));

    private string GetEmail() => User.FindFirstValue(ClaimTypes.Email)
        ?? User.FindFirstValue("email")
        ?? string.Empty;

    private IActionResult ToActionResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Ok(result);
        var error = result.Errors.FirstOrDefault() ?? Error.Failure();
        return StatusCode(error.ErrorType == ErrorType.NotFound ? StatusCodes.Status404NotFound : StatusCodes.Status400BadRequest, result);
    }
}
