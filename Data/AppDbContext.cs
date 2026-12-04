using Microsoft.EntityFrameworkCore;
using ESAPAPI.Models;

namespace ESAPAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<NewsCategory> NewsCategories
            { get; set; }
        public DbSet<News> News => Set<News>();

        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
        public DbSet<PersonalTask> PersonalTasks => Set<PersonalTask>();
        public DbSet<SonaTask> SonaTasks
            { get; set; }
    }
}
