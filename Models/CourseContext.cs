using Microsoft.EntityFrameworkCore;

namespace basics.Models
{
    public class CourseContext : DbContext
    {
        public CourseContext(DbContextOptions<CourseContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<KursKayit> KursKayits { get; set; }
    }
}
