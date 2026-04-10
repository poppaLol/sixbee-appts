    using Npgsql;

namespace SixBee.Appointments.Data;

public class SixBeeDb
{
    private readonly IConfiguration _configuration;

    public SixBeeDb(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public NpgsqlConnection OpenConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing connection string.");

        var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        return conn;
    }
}