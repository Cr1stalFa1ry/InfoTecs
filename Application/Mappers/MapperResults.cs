using Domain.Entities;
using Domain.Models;

namespace Application.Mappers;

public static class MapperResults
{
    public static ResultEntity ToEntity(this ResultModel model)
    {
        return new ResultEntity
        {
            Id = model.Id,
            FileName = model.FileName,
            TimeDelta = model.TimeDelta,
            MinDate = model.MinDate,
            AvgExecutionTime = model.AvgExecutionTime,
            AvgValue = model.AvgValue,
            MedianaByValue = model.MedianaByValue,
            MaxValue = model.MaxValue,
            MinValue = model.MinValue
        };
    }

    public static ResultModel ToModel(this ResultEntity entity)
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
