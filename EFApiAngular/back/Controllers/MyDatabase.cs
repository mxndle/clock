using HelloWorldApi.EF.Public;
using Microsoft.EntityFrameworkCore;
namespace HelloWorldApi
{
    public class MyDatabase : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Programm> Programms => Set<Programm>();
        public DbSet<Right> Rights => Set<Right>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=5454");
            //optionsBuilder.LogTo(Console.WriteLine);
        }
    }
}


