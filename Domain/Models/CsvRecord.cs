using System;
using Domain.Entities;

namespace Domain.Models;

public class CsvRecord
{ 
    public int ResultId { get; set; }
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }

    public static ValueEntity ToEntity(CsvRecord csvRecord)
    {
        return new ValueEntity
        {
            ResultId = csvRecord.ResultId,
            Date = csvRecord.Date,
            ExecutionTime = csvRecord.ExecutionTime,
            Value = csvRecord.Value
        };
    }
}
