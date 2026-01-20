using System;
using Domain.Entities;

namespace Domain.Models;

public class ResultModel
{
    public int Id { get; set; }
    public string FileName { get; set; } = String.Empty;
    public double TimeDelta { get; set; } // дельта времени Date в секундах (max Date – min Date)
    public DateTimeOffset MinDate { get; set; } // минимальное дата и время, как момент запуска первой операции (Date)
    public double AvgExecutionTime {get;set;} // среднее время выполнения (ExecutionTime)
    public double AvgValue { get; set; } // среднее значение по показателям
    public double MedianaByValue { get; set; } // медиана по показателям (Value)
    public double MaxValue { get; set; } // максимальное значение показателя
    public double MinValue { get; set; } // минимально значение показателя

    public static ResultModel CreateModel(ResultsEntity entity)
    {
        return new ResultModel
        {
            Id = entity.Id,
            FileName = entity.FileName,
            TimeDelta = entity.TimeDelta,
            MinDate = entity.MinDate,
            AvgExecutionTime = entity.AvgExecutionTime,
            AvgValue = entity.AvgValue,
            MedianaByValue = entity.MedianaByValue,
            MaxValue = entity.MaxValue,
            MinValue = entity.MinValue
        };
    }
}
