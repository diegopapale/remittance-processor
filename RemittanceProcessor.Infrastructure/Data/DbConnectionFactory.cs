using System.Data;
using Npgsql;
using Microsoft.Extensions.Configuration;

namespace RemittanceProcessor.Infrastructure.Data;

public class DbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_configuration.GetConnectionString("Postgres"));
    }
}
