using Microsoft.EntityFrameworkCore;
using PaymentService.Model;

namespace PaymentService.Database_Context
{
    public class DatabaseContext :DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }
        public DbSet<Payment> Payments { get; set; }
    }
}
