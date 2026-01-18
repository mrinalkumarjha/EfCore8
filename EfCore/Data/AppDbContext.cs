using Microsoft.EntityFrameworkCore;

namespace EfCore.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):  base(options)
        {
            
        }

        DbSet<Book> Books {  get; set; }
        DbSet<Language> Languages { get; set; }
        DbSet<Currencies> Currencies { get; set; }
    }
}
