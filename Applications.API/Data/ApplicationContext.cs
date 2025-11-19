using Applications.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Applications.API.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        public DbSet<Application> Applications { get; set; }
    }
}