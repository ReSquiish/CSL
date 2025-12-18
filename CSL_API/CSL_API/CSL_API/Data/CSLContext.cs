using Microsoft.EntityFrameworkCore;

namespace CSL_API.Data
{
    public class CSLContext : DbContext
    {
        public CSLContext(DbContextOptions<CSLContext> options) : base(options){}
        public DbSet<Entities.Snippet> Snippets { get; set; } = null!;
        public DbSet<Entities.Language> Languages { get; set; } = null!;
        public DbSet<Entities.Type> Types { get; set; } = null!;
        public DbSet<Entities.User> Users { get; set; } = null!;


    }
}
