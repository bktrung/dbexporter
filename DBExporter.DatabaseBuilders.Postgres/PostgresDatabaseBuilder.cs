using DatabaseObjects;
using Npgsql;

namespace DBExporter.DatabaseBuilders.Postgres;

public class PostgresDatabaseBuilder(string connectionString) : IExportSourceBuilder
{
    private readonly string _connectionString =
        connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    public ExportSource Build(string selectQuery)
    {
        try
        {
            var conn = new NpgsqlConnection(
                _connectionString); // don't use using here, we need to keep it open to read data
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = selectQuery;

            var reader = cmd.ExecuteReader();

            var database = new ExportSource()
            {
                Connection = conn,
                Reader = reader,
            };

            return database;
        }
        catch
        {
            throw;
        }
    }
}