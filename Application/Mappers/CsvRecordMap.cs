using Domain.Models;
using CsvHelper.Configuration;

namespace Application.Mappers;

public sealed class CsvRecordMap : ClassMap<CsvRecord>
{
    public CsvRecordMap()
    {
        Map(m => m.Date).Name("Date")
            .TypeConverterOption.Format("yyyy-MM-ddTHH-mm-ss.ffffZ");
        Map(m => m.ExecutionTime).Name("ExecutionTime");
        Map(m => m.Value).Name("Value");
    }
}
