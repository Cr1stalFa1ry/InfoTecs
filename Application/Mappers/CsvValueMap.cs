using Domain.Models;
using CsvHelper.Configuration;

namespace Application.Mappers;

public sealed class CsvValueMap : ClassMap<ValueModel>
{
    public CsvValueMap()
    {
        Map(m => m.Date).Name("Date")
            .TypeConverterOption.Format("yyyy-MM-ddTHH-mm-ss.ffffZ");
        Map(m => m.ExecutionTime)
            .Name("ExecutionTime")
            .Validate(args => !string.IsNullOrWhiteSpace(args.Field));
        Map(m => m.Value)
            .Name("Value")
            .Validate(args => !string.IsNullOrWhiteSpace(args.Field));
    }
}
