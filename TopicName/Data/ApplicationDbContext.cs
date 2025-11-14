using Microsoft.EntityFrameworkCore;

namespace TopicName.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Models.Topic> Topics { get; set; }
    }
}
