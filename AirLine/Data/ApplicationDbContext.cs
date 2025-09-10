using AirLine.Models;
using Microsoft.EntityFrameworkCore;

namespace AirLine.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=AHMED;Database=AirLineDbContext;Trusted_Connection=True;TrustServerCertificate=True");
        }


        public DbSet<Aircraft> Aircraft { get; set; }
        public DbSet<Airline> Airlines  { get; set; }
        public DbSet<AirlinePhone> AirlinePhones { get; set; }
        public DbSet<Transaction> Transactions  { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeQualification> EmployeeQualifications { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AircraftRoute> AircraftRoutes  { get; set; }


    }
}
