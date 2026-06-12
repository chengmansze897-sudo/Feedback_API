using Microsoft.EntityFrameworkCore;
using IssueFeedback_API.Model;

namespace IssueFeedback_API.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }

        public ApplicationDBContext() { }

        
         public DbSet<IssueCategory> IssueCategories { get; set; }
        public DbSet<IssuePriority> IssuePriorities { get; set; }
         public DbSet<IssueStatus> IssueStatuses { get; set; }
         public DbSet<IssueType> IssueTypes { get; set; }
         public DbSet<Issue> Issues { get; set; }
         public DbSet<Solution> Solutions { get; set; }
         public DbSet<SolutionComponent> SolutionComponents { get; set; }
         public DbSet<Note> Notes { get; set; }
         public DbSet<FileAttachment> FileAttachments { get; set; }
        public DbSet<Comment> Comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
         {
             // 为 IssueCategory 实体强制指定主键
             modelBuilder.Entity<IssueCategory>()
                 .HasKey(ic => ic.CategoryId);

             // 为其他所有实体也强制指定主键，以防万一
             modelBuilder.Entity<IssuePriority>().HasKey(ip => ip.PriorityId);
             modelBuilder.Entity<IssueStatus>().HasKey(is_ => is_.StatusId);
             modelBuilder.Entity<IssueType>().HasKey(it => it.TypeId);
             modelBuilder.Entity<Issue>().HasKey(i => i.IssueId);
             modelBuilder.Entity<Solution>().HasKey(s => s.SolutionId);
             modelBuilder.Entity<SolutionComponent>().HasKey(sc => sc.ComponentId);
             modelBuilder.Entity<Note>().HasKey(n => n.NoteId);
             modelBuilder.Entity<FileAttachment>().HasKey(f => f.FileId);

             // 配置表名（可选，但加上更安全）
             modelBuilder.Entity<IssueCategory>().ToTable("IssueCategories");
             modelBuilder.Entity<IssuePriority>().ToTable("IssuePriorities");
             // ... 其他实体的表名配置
         }

       
    }
}