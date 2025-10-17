using Manger_And_Employee_Details.Models.Entites;
using Microsoft.EntityFrameworkCore;


namespace Manger_And_Employee_Details.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Manager> Manager { get; set; }

       public DbSet<Employee> Employee { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                        .Property(e => e.Id)
                        .ValueGeneratedOnAdd();

            modelBuilder.Entity<Employee>()
                        .HasOne(e => e.Manager)
                        .WithMany(m => m.Employee)
                        .HasForeignKey(e => e.ManagerId)
                        .IsRequired();

            modelBuilder.Entity<Manager>()
                        .HasKey(m => m.Id);

            modelBuilder.Entity<Manager>()
                        .Property(m => m.Id)
                        .ValueGeneratedOnAdd()
                        .IsRequired();
        }

    }

}
