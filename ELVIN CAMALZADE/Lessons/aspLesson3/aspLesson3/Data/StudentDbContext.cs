using aspLesson3.Entities;
using Microsoft.EntityFrameworkCore;

namespace aspLesson3.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options): base(options) { }

        public DbSet<Student> Students { get; set; }
    }
}
