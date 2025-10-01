using System.IO.Compression;
using DatabaseObjects;
using DBExporter.DatabaseBuilders;
using DBExporter.DatabaseWriter;
using DBExporter.DatabaseWriter.Abstractions;
using DBExporter.Options;

namespace DBExporter;

class Program
{
    private static readonly IDataWriterFactory WriterFactory = new DatabaseWriterFactory();
    
    static void Main(string[] args)
    {
        DatabaseExportOptions? options = null;
        try
        {
            var optionBuilder = new DatabaseExportOptionsBuilder(args, [SourceOptionsValidator.Instance]);
            options = optionBuilder.Build();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        if (options == null)
        {
            return;
        }

        var databaseBuilder = DatabaseBuilderFactory.Connect(options.DatabaseOptions.ServerType,
            options.DatabaseOptions.ConnectionString);
        if (databaseBuilder == null) // this will never happen
        {
            Console.WriteLine("Could not find database builder");
            return;
        }

        try
        {
            using var database = databaseBuilder.Build(options.DatabaseOptions.SelectQuery);

            if (options.ExportOptions.ZipCompressed)
            {
                ExportToZipFile(database, options.ExportOptions);
            }
            else
            {
                using var stream = new FileStream(options.ExportOptions.FileName, FileMode.Create, FileAccess.Write,
                    FileShare.None);
                Export(database, stream, options.ExportOptions);
                stream.Close();
            } 
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void Export(ExportSource database, Stream stream, ExportOptions exportOptions)
    {
        var dataWriter = WriterFactory.GetDataWriter(exportOptions.ExportFormats);
        dataWriter.WriteData(database, stream);
    }

    private static void ExportToZipFile(ExportSource database, ExportOptions exportOptions)
    {
        using FileStream zipFile = new(exportOptions.FileName, FileMode.Create);
        using (ZipArchive archive = new(zipFile, ZipArchiveMode.Update))
        {
            var entryName = Path.GetFileName(exportOptions.FileName);

            if (!Path.GetExtension(entryName).EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                entryName = Path.GetFileNameWithoutExtension(entryName);
            }
            
            var zipEntry = archive.CreateEntry(entryName);
            var stream =  zipEntry.Open();
            
            Export(database, stream, exportOptions);
            
            stream.Flush();
        }
        zipFile.Close();
    }
}   