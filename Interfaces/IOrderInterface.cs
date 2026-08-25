using menssageria.DTO.order;

namespace menssageria.Interfaces;

public interface IOrderInterface
{
  Task<OrderDTO> create(OrderDTO order);
  Task<UpdateOrderDTO> update(UpdateOrderDTO order);
}