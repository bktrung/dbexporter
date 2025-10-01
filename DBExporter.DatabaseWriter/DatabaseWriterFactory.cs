using DBExporter.DatabaseWriter.Abstractions;
using DBExporter.DatabaseWriter.Csv;
using DBExporter.Options;

namespace DBExporter.DatabaseWriter;

public class DatabaseWriterFactory : IDataWriterFactory
{
    public IDataWriter GetDataWriter(ExportFormats exportFormat)
    {
        return exportFormat switch
        {
            ExportFormats.Csv => new CsvDataWriter(),
            _ => throw new NotSupportedException($"Export format '{exportFormat}' is not supported."),
        };
    }
}