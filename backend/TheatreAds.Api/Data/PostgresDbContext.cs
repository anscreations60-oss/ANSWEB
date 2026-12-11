using Microsoft.EntityFrameworkCore;

namespace TheatreAds.Api.Data;

/// <summary>
/// PostgreSQL-targeted EF Core DbContext sharing the exact entity model of AppDbContext
/// while keeping PostgreSQL migrations isolated under Migrations/Postgres.
/// </summary>
public class PostgresDbContext : AppDbContext
{
    public PostgresDbContext(DbContextOptions<PostgresDbContext> options)
        : base(options)
    {
    }
}
