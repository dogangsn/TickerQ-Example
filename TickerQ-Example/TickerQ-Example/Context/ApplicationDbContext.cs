using Microsoft.EntityFrameworkCore;

namespace TickerQ_Example.Context
{
    public sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
