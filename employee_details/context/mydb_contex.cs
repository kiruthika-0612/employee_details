using employee_details.model;
using Microsoft.EntityFrameworkCore;

namespace employee_details.context
{
    public class mydb_contex : DbContext
    {
        public mydb_contex(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Employee_model> details { get; set; }
    }
}
