using Microsoft.EntityFrameworkCore;
using OhioLIS_Project.Models;

namespace OhioLIS_Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        //Setup to database
        public DbSet<UserDataViewModel> Users { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : base(option)
        {
        }
    }
}
