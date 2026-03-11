using File_Upload_API.Models;
using Microsoft.EntityFrameworkCore;

namespace File_Upload_API.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)   
        {
            
        }

        public DbSet<FileRecord> Files { get; set; }
    }
}
