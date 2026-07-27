using System;
using Domain.Entities;

namespace Domain.Models;

public class ValueModel
{ 
    public int ResultId { get; set; }
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}
