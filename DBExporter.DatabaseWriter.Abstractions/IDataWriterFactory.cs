using DBExporter.Options;

namespace DBExporter.DatabaseWriter.Abstractions;

public interface IDataWriterFactory
{
    IDataWriter? GetDataWriter(ExportFormats exportFormat);
}