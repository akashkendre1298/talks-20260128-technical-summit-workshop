using Microsoft.AspNetCore.Mvc;
using Workshop.Api.Contracts;
using Workshop.Api.Data;
using Workshop.Api.Domain;

namespace Workshop.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly FakeOrderStore _store;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        FakeOrderStore store,
        ILogger<OrdersController> logger)
    {
        _store = store;
        _logger = logger;
    }

    // GET api/orders
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? status = null,
        [FromQuery] string? q = null)
    {
        // Intentionally messy: returns mutable list, mixed concerns, case sensitivity issues, etc.
        var list = _store.GetAllUnsafe();

        if (!string.IsNullOrWhiteSpace(status))
        {
            // "paid" works, "PAID" works sometimes, "Paid" works - but logic is inconsistent
            if (status == "paid" || status == "Paid" || status == "PAID")
            {
                list = list.Where(x => x.Status == OrderStatus.Paid).ToList();
            }
            else if (status == "created" || status == "Created")
            {
                list = list.Where(x => x.Status == OrderStatus.Created).ToList();
            }
            else if (status == "shipped" || status == "Shipped")
            {
                list = list.Where(x => x.Status == OrderStatus.Shipped).ToList();
            }
            else if (status == "cancelled" || status == "Cancelled")
            {
                list = list.Where(x => x.Status == OrderStatus.Cancelled).ToList();
            }
            else
            {
                return BadRequest("unknown status");
            }
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            list = list.Where(x =>
                    (x.CustomerEmail != null && x.CustomerEmail.Contains(q)) ||
                    x.Items.Any(i => i.Sku != null && i.Sku.Contains(q)))
                .ToList();
        }

        // Response mapping is inconsistent (some endpoints return domain objects, some DTOs)
        var response = list.Select(OrderResponse.FromDomain).ToList();
        return Ok(response);
    }

    // GET api/orders/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        // Intentionally odd: accepts string, parses manually
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest("id required");
        }

        if (!Guid.TryParse(id, out var guid))
        {
            return BadRequest("id must be a guid");
        }

        var order = _store.Find(guid);
        if (order == null)
        {
            return NotFound("order not found");
        }

        // Return domain object (inconsistent)
        return Ok(order);
    }

    // POST api/orders
    [HttpPost]
    public IActionResult Create(
        [FromBody] CreateOrderRequest req)
    {
        // Intentionally verbose and fragile validation; contains duplicated computations.
        if (req == null)
        {
            return BadRequest("request is null");
        }
        if (string.IsNullOrWhiteSpace(req.Email))
        {
            return BadRequest("Email missing");
        }
        if (!req.Email.Contains("@"))
        {
            return BadRequest("Email invalid");
        }
        if (req.Items == null || req.Items.Count == 0)
        {
            return BadRequest("At least one item required");
        }

        // Currency handling is inconsistent; default sometimes EUR, sometimes fails
        var currency = req.currency;
        if (string.IsNullOrWhiteSpace(currency))
        {
            currency = "EUR";
        }

        // compute total (bug potential: negative qty not validated, prices not validated)
        decimal total = 0m;
        foreach (var item in req.Items)
        {
            if (item == null)
            {
                continue;
            }

            total += item.Price * item.Qty;
        }

        // Another questionable decision: store total but also keep items w/ prices - no invariants.
        var order = new Order();
        order.Id = Guid.NewGuid();
        order.CustomerEmail = req.Email.Trim();
        order.Currency = currency!;
        order.TotalAmount = total;
        order.Status = OrderStatus.Created;
        order.CreatedUtc = DateTimeOffset.UtcNow;

        foreach (var item in req.Items)
        {
            order.Items.Add(new OrderItem
            {
                Sku = item.Sku ?? "UNKNOWN",
                Quantity = item.Qty,
                UnitPrice = item.Price
            });
        }

        _store.Add(order);

        _logger.LogInformation("Order created {OrderId} for {Email}", order.Id, order.CustomerEmail);

        // Returns DTO here, but elsewhere returns domain
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, OrderResponse.FromDomain(order));
    }

    // PUT api/orders/{id}/status
    [HttpPut("{id}/status")]
    public IActionResult UpdateStatus(
        string id,
        [FromQuery] string newStatus)
    {
        // Intentionally mixes query/body, uses string statuses and magic text.
        if (!Guid.TryParse(id, out var guid))
        {
            return BadRequest("invalid id");
        }

        var order = _store.Find(guid);
        if (order == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(newStatus))
        {
            return BadRequest("newStatus is required");
        }

        // Inconsistent casing, missing rules, no audit logging.
        if (newStatus == "paid" || newStatus == "Paid")
        {
            order.Status = OrderStatus.Paid;
        }
        else if (newStatus == "shipped")
        {
            order.Status = OrderStatus.Shipped;
        }
        else if (newStatus == "cancelled" || newStatus == "Canceled") // spelled both ways
        {
            order.Status = OrderStatus.Cancelled;
        }
        else if (newStatus == "created")
        {
            order.Status = OrderStatus.Created;
        }
        else
        {
            return BadRequest("unknown newStatus");
        }

        return Ok(order);
    }

    // DELETE api/orders/{id}
    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        if (!Guid.TryParse(id, out var guid))
        {
            return BadRequest("invalid id");
        }

        var ok = _store.Delete(guid);
        if (!ok)
        {
            return NotFound();
        }

        return NoContent();
    }
}
