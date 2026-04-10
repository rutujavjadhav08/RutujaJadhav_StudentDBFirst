using Microsoft.EntityFrameworkCore;
using StudentDBFirst.Models;


namespace StudentDBFirst.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}
