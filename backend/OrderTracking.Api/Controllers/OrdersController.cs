using Microsoft.AspNetCore.Mvc;
using OrderTracking.Application.Common.Models;
using OrderTracking.Application.Orders;
using OrderTracking.Application.Orders.DTOs;

namespace OrderTracking.Api.Controllers;

[ApiController]
[Route("api/customers/{customerId:int}/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrdersService _service;

    public OrdersController(IOrdersService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetCustomerOrders(
        int customerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetCustomerOrdersAsync(customerId, page, pageSize, from, to, minAmount, maxAmount, ct);
        return Ok(result);
    }
}