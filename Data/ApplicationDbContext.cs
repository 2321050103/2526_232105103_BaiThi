using Microsoft.EntityFrameworkCore;
using _2526_2321050103_BaiThi.Models;

namespace _2526_2321050103_BaiThi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<LopHoc> LopHoc { get; set; } = null!; 
    }
}