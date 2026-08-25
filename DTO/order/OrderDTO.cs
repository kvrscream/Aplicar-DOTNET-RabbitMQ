using System;

namespace menssageria.DTO.order;

public class OrderDTO 
{
  public string title { get; set; }

  public bool status { get; set; }

  public int userId { get; set; }

  public DateTime? created { get; set; }
}