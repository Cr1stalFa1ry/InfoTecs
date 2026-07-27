using Domain.Models;

namespace Domain.Entities;

public class ResultEntity
{
    public int Id { get; set; }
    public List<ValueEntity> Values { get; set; } = new(); 
    public string FileName { get; set; } = String.Empty; 
    public double TimeDelta { get; set; } 
    public DateTimeOffset MinDate { get; set; } 
    public double AvgExecutionTime { get; set; } 
    public double AvgValue { get; set; } 
    public double MedianaByValue { get; set; } 
    public double MaxValue { get; set; } 
    public double MinValue { get; set; }

    public static ResultEntity CreateEntity(List<ValueModel> recordsList, string fileName)
    {
        var maxDate = recordsList.Max(r => r.Date);
        var minDate = recordsList.Min(r => r.Date);
        var valuesList = recordsList.Select(r => r.Value).OrderBy(v => v).ToList();
        
        // Расчет медианы
        int count = valuesList.Count;
        double mediana = count % 2 == 1 
            ? valuesList[count / 2] 
            : (valuesList[count / 2 - 1] + valuesList[count / 2]) / 2.0;

        return new ResultEntity
        {   
            FileName = fileName,
            TimeDelta = (maxDate - minDate).TotalSeconds,
            MinDate = minDate,
            AvgExecutionTime = Math.Round(recordsList.Average(r => r.ExecutionTime), 3),
            AvgValue = Math.Round(recordsList.Average(r => r.Value), 3), 
            MedianaByValue = Math.Round(mediana, 3),
            MaxValue = recordsList.Max(r => r.Value),
            MinValue = recordsList.Min(r => r.Value)
        };
    }
}