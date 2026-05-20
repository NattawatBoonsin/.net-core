using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet9.Entity;
using WebApiDotnet9.Models;

namespace WebApiDotnet9.Data
{
    public class WebDbContext : IdentityDbContext<Users>
    {
        public WebDbContext(DbContextOptions options) : base(options){}

        public DbSet<Customers> Customers { get; set; }
        public DbSet<Prices> Prices { get; set; } 
    }
}
