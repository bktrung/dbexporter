using DatabaseObjects;
using DBExporter.DatabaseBuilders.Postgres;
using DBExporter.Options;

namespace DBExporter.DatabaseBuilders;

public class DatabaseBuilderFactory
{
    public static IExportSourceBuilder? Connect(ServerTypes serverType, string connectionString)
    {
        return serverType switch
        {
            ServerTypes.Postgres => new PostgresDatabaseBuilder(connectionString),
            _ => null,
        };
    }
}