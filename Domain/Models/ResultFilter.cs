public class ResultFilter
{
    public string? FileName { get; set; }

    // Диапазон времени запуска
    public DateTimeOffset? StartDateFrom { get; set; }
    public DateTimeOffset? StartDateTo { get; set; }
    
    // Диапазон среднего показателя
    public double? MinAvgValue { get; set; }
    public double? MaxAvgValue { get; set; }

    // Диапазон среднего времени выполнения
    public double? MinAvgExecutionTime { get; set; }
    public double? MaxAvgExecutionTime { get; set; }
}
