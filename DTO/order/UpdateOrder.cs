using System;

namespace menssageria.DTO.order;

public class UpdateOrderDTO 
{
  public bool status { get; set; }

  public DateTime? Updated { get; set; }
}