using Microsoft.EntityFrameworkCore;

namespace CRUD_Form.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CRUD_Form.Models.Contact> Contacts { get; set; }
    }
}
