using Microsoft.EntityFrameworkCore;
using TrainingProject.Models;

namespace TrainingProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Studentsss { get; set; }

        public DbSet<Registration> Registrations { get; set; }

        public DbSet<Technology> Technologies { get; set; }

        public DbSet<InterviewQuestions> InterviewQuestions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InterviewQuestions>()
                .HasOne(x => x.Technology)
                .WithMany(x => x.InterviewQuestions)
                .HasForeignKey(x => x.TechnologyId);

            base.OnModelCreating(modelBuilder);
        }
    }
}