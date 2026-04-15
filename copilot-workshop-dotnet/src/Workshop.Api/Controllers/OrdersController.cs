using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Contracts;
using Workshop.Api.Services;

namespace Workshop.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    // GET api/orders
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? status = null,
        [FromQuery] string? q = null)
    {
        var response = _orderService.GetOrders(status, q);
        return Ok(response);
    }

    // GET api/orders/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var order = _orderService.GetOrderById(id);
        if (order == null)
        {
            return NotFound("order not found");
        }

        return Ok(OrderResponse.FromDomain(order));
    }

    // POST api/orders
    [HttpPost]
    public IActionResult Create([FromBody] CreateOrderRequest req)
    {
        var validationErrors = OrderValidator.ValidateAndSanitize(req);
        if (validationErrors.Any())
        {
            return BadRequest(new { Errors = validationErrors });
        }

        var response = _orderService.CreateOrder(req);
        _logger.LogInformation("Order created {OrderId} for {Email}", response.Id, response.CustomerEmail);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    // PUT api/orders/{id}/status
    [HttpPut("{id}/status")]
    public IActionResult UpdateStatus(
        Guid id,
        [FromQuery] string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
        {
            return BadRequest("newStatus is required");
        }

        var order = _orderService.UpdateOrderStatus(id, newStatus);
        if (order == null)
        {
            return NotFound("Order not found or status invalid");
        }

        return Ok(OrderResponse.FromDomain(order));
    }

    // DELETE api/orders/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var ok = _orderService.DeleteOrder(id);
        if (!ok)
        {
            return NotFound();
        }

        return NoContent();
    }
}
