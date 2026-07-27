using Domain.Entities;
using Domain.Models;

namespace Application.Mappers;

public static class MapperValues
{
    public static ValueModel ToModel(this ValueEntity entity)
    {
        return new ValueModel
        {
            Date = entity.Date,
            ExecutionTime = entity.ExecutionTime,
            Value = entity.Value,
            ResultId = entity.ResultId
        };
    }

    public static ValueEntity ToEntity(this ValueModel record)
    {
        return new ValueEntity
        {
            Date = record.Date,
            ExecutionTime = record.ExecutionTime,
            Value = record.Value,
            ResultId = record.ResultId 
        };
    }
}
