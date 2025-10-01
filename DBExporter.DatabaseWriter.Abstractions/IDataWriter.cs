using DatabaseObjects;

namespace DBExporter.DatabaseWriter.Abstractions;

public interface IDataWriter
{
    void WriteData(ExportSource database, Stream stream);
}