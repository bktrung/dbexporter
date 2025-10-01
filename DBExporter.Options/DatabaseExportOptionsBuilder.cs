namespace DBExporter.Options;

/*
 * Usage: dbexport <connectionstring> <select query> [-f:filename] [-server:<Postgres>] [-format:<csv|json>] [-compress] [-adt]
 */
public class DatabaseExportOptionsBuilder(string[] args, IEnumerable<IDatabaseExportOptionsValidator> validators)
{
    private readonly string[] _args = args;
    private readonly IEnumerable<IDatabaseExportOptionsValidator> _validators = validators ?? [];
    public Func<DateTime> CurrentTimeFunc { get; set; } = () => DateTime.Now;
    public string FileDateTimeFormat { get; set; } = "yyyy-MM-dd HH:mm:ss";

    public DatabaseExportOptions Build()
    {
        var options = Parse(_args);
        return options;
    }

    protected DatabaseExportOptions Parse(string[] args)
    {
        if (args == null || args.Length < 2)
        {
            throw new ArgumentException("Missing required parameters");
        }
        
        var options = new DatabaseExportOptions();
        var i = 0;
        
        options.DatabaseOptions.ConnectionString = args[i++];
        options.DatabaseOptions.SelectQuery = args[i++];

        for (; i < args.Length; i++)
        {
            var arg = args[i];

            if (arg.StartsWith("-f:"))
            {
                options.ExportOptions.FileName = arg[3..];
            }
            else if (arg.StartsWith("-server:"))
            {
                var serverTypeName = arg[8..];
                if ("Postgres".Equals(serverTypeName, StringComparison.OrdinalIgnoreCase))
                {
                    options.DatabaseOptions.ServerType = ServerTypes.Postgres;
                }
                else
                {
                    throw new ArgumentOutOfRangeException($"Unknown server type: {serverTypeName}");
                }
            }
            else if (arg.StartsWith("-format"))
            {
                var formatName = arg[8..];
                if ("csv".Equals(formatName, StringComparison.OrdinalIgnoreCase))
                {
                    options.ExportOptions.ExportFormats = ExportFormats.Csv;
                }
                else if ("json".Equals(formatName, StringComparison.OrdinalIgnoreCase))
                {
                    options.ExportOptions.ExportFormats = ExportFormats.Json;
                }
                else
                {
                    throw new ArgumentOutOfRangeException($"Unknown export format: {formatName}");
                }
            }
            else if ("-compress".Equals(arg))
            {
                options.ExportOptions.ZipCompressed = true;
            }
            else if ("-adt".Equals(arg))
            {
                options.ExportOptions.AppendExportTimeToFileName = true;
            }
            else if (arg.StartsWith("-q:"))
            {
                options.DatabaseOptions.SelectQuery = arg[3..];
            }
            else if (arg.StartsWith("-t:"))
            {
                options.DatabaseOptions.SelectQuery = arg[3..];
            }
            else
            {
                throw new ArgumentException($"Unknown option: {arg}");
            }
        }

        if (options.ExportOptions.AppendExportTimeToFileName)
        {
            options.ExportOptions.FileName += $"-{CurrentTimeFunc().ToString(FileDateTimeFormat)}";
        }

        if (options.ExportOptions.ExportFormats == ExportFormats.Csv)
        {
            options.ExportOptions.FileName += ".csv";
        }
        else if (options.ExportOptions.ExportFormats == ExportFormats.Json)
        {
            options.ExportOptions.FileName += ".json";
        }
        
        if (options.ExportOptions.ZipCompressed)
        {
            options.ExportOptions.FileName += ".zip";
        }
        
        return Validate(options);
    }

    protected DatabaseExportOptions Validate(DatabaseExportOptions options)
    {
        foreach (var arg in _validators)
        {
            arg.Validate(options);
        }

        return options;
    }
}