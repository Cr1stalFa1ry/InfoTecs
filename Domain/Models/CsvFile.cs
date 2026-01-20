using System;

namespace Domain.Models;

public class CsvFile
{ 
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}
