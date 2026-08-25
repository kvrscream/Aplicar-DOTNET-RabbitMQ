using System;

namespace menssageria.Models;

class OrderModel 
{
  public int? id { get; set; }

  public string title { get; set; }

  public bool status { get; set; }

  public int userId { get; set; }

  public DateTime? created { get; set; }

  public DateTime? updated { get; set; }
}