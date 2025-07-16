using Microsoft.EntityFrameworkCore;

namespace IMMS_WebMVC.Data
{
    public class IMMSDbContext : DbContext
    {
        public IMMSDbContext(DbContextOptions<IMMSDbContext> options)
            : base(options)
        {
        }

        // 这里添加你的 DbSet，例如：
        // public DbSet<Person> Persons { get; set; }
    }
}