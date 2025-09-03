using Microsoft.EntityFrameworkCore;
using Exit_Interview_Analytics.Models;

namespace Exit_Interview_Analytics.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<SurveyResponse> SurveyResponses { get; set; } = null!;
        public DbSet<DescriptiveResponse> DescriptiveResponses { get; set; } = null!;
        public DbSet<MultipleChoiceResponse> MultipleChoiceResponses { get; set; } = null!;
        public DbSet<RatingResponse> RatingResponses { get; set; } = null!;
        public DbSet<YesNoResponse> YesNoResponses { get; set; } = null!;
        public DbSet<SurveyQuestion> SurveyQuestions { get; set; } = null!;
        public DbSet<SurveyQuestionOption> SurveyQuestionOptions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Employee primary key and unique index on EmployeeCode
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.Id);

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeCode)
                .IsUnique();

            // Configure SurveyResponse to Employee relationship
            modelBuilder.Entity<SurveyResponse>()
                .HasOne(s => s.Employee)
                .WithMany()
                .HasForeignKey(s => s.EmployeeId)
                .HasPrincipalKey(e => e.Id);
        }
    }
}