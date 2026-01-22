namespace Domain.Entities;
public class ValueEntity
{ 
    public int Id { get; set; }
    public int ResultId { get; set; }
    public ResultEntity Result { get; set; } = null!; 
    public DateTimeOffset Date { get; set; }
    public double ExecutionTime { get; set; }
    public double Value { get; set; }
}