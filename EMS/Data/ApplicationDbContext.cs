using Microsoft.EntityFrameworkCore;
using EMS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace EMS.Data
{
    public class ApplicationDbContext :IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // Add DbSets (tables)
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Registration> Registrations { get; set; }
    }
}
