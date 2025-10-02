namespace DBExporter.Options;

public class SourceOptionsValidator : IDatabaseExportOptionsValidator
{
    public void Validate(DatabaseExportOptions options)
    {
        ArgumentNullException.ThrowIfNull(options, nameof(options));

        if (string.IsNullOrWhiteSpace(options.DatabaseOptions.SelectQuery))
        {
            throw new ArgumentException("Select query is required");
        }
    }

    public static readonly SourceOptionsValidator Instance = new(); // normally we only need exactly 1 instance
}