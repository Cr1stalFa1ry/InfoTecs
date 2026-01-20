using System;

namespace Domain.Entities;

public class ValuesEntity
{ 
    public int Id { get; set; }
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}
