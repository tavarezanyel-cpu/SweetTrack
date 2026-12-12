using BakeryOrderControl.Application.Interfaces;
using BakeryOrderControl.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace BakeryOrderControl.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service) => _service = service;

    // GET api/orders?customer=ana&date=2026-12-10  (both filters are optional)
    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> Search([FromQuery] string? customer, [FromQuery] DateTime? date)
    {
        if (!string.IsNullOrWhiteSpace(customer))
        {
            var byCustomer = await _service.FindAsync(customer);
            return Ok(date is null ? byCustomer : byCustomer.Where(o => o.OrderDate.Date == date.Value.Date).ToList());
        }

        if (date is not null)
            return Ok(await _service.FindAsync(date.Value));

        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id) => Ok(await _service.FindAsync(id));

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}/deliver")]
    public async Task<ActionResult<OrderDto>> Deliver(int id) => Ok(await _service.MarkAsDeliveredAsync(id));

    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id) => Ok(await _service.CancelAsync(id));
}
