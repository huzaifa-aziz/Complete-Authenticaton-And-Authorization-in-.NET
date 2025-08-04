using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Auth.Models;

namespace Auth.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        // ✅ Constructor required for AddDbContext
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

    }
}
