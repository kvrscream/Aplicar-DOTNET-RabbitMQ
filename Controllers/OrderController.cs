using Microsoft.AspNetCore.Mvc;
using menssageria.DTO.order;
using menssageria.Services;
using menssageria.Interfaces;

namespace menssageria.Controllers;

[Route("api/orders")]
[ApiController]
public class OrderController : Controller
{
  private readonly IOrderInterface _services;
  private readonly IRabbitMQ _rabbitMQ;
  public OrderController(IOrderInterface service, IRabbitMQ rabbitMQ)
  {
    _services = service;
    _rabbitMQ = rabbitMQ;
  }

  [HttpPost("receive")]
  public async Task<IActionResult> ReceiveOrder([FromBody] OrderDTO order)
  {
    var data = _services.create(order: order);
    await _rabbitMQ.PublishAsync("orders", data);
    return Accepted(new
    {
      message = "Pedido recebido e enviado para processamento."
    });
  }

}
