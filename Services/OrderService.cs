

using menssageria.DTO.order;
using menssageria.Interfaces;

namespace menssageria.Services;

public class OrderServices : IOrderInterface
{
  public async Task<OrderDTO> create(OrderDTO order)
  {
    order.created = DateTime.Now;
    return order;
  }

  public async Task<UpdateOrderDTO> update(UpdateOrderDTO order)
  {
    order.Updated = DateTime.Now;
    order.status = true;
    return order;
  }
}