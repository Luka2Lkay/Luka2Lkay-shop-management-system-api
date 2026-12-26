using Microsoft.EntityFrameworkCore; 
using shop_management_system_api.Models;

namespace shop_management_system_api.Data
{
    public class ShopManagementContext : DbContext
    {
       public ShopManagementContext(DbContextOptions options) : base(options) { 

        }

        public DbSet<Manager> Managers { get; set; }
        public DbSet<Employee> Employees { get; set; }
      
    }
}
