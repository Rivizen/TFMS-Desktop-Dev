using Npgsql;

namespace TFMS
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            "Host=localhost;" +
            "Port=5432;" +
            "Database=tfms12;" +
            "Username=postgres;" +
            "Password=charith;";

        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}