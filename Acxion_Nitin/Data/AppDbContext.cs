using Acxion_Nitin.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Acxion_Nitin.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserLogin> Users { get; set; }


        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
