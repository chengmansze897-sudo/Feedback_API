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

        
        public DbSet<User> Users { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<IssueCategory> IssueCategories { get; set; }
        public DbSet<IssuePriority> IssuePriorities { get; set; }
        public DbSet<IssueStatus> IssueStatuses { get; set; }
        public DbSet<IssueType> IssueTypes { get; set; }  // ← 只保留这一个
        public DbSet<Solution> Solutions { get; set; }
        public DbSet<SolutionComponent> SolutionComponents { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<FileAttachment> FileAttachments { get; set; }
        public DbSet<Comment> Comments { get; set; }

        
        public DbSet<Organisation> Organisations { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Tenancy> Tenancies { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<ContractorType> ContractorTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.ToTable("tblPerson");
                entity.Property(u => u.Id).HasColumnName("PersonID");
                entity.Property(u => u.Email).HasColumnName("EmailAddress");
                entity.Property(u => u.FirstName).HasColumnName("FirstName");
                entity.Property(u => u.LastName).HasColumnName("LastName");
                entity.Property(u => u.PasswordHash).HasColumnName("PasswordHash");
                entity.Property(u => u.Role).HasColumnName("Role");
                entity.Property(u => u.CompanyId).HasColumnName("CompanyID");
                entity.Property(u => u.CreatedAt).HasColumnName("createdDate");
                entity.Property(u => u.CreatedById).HasColumnName("createdByID");
                entity.Property(u => u.AutoCreateTasks).HasColumnName("AutoCreateTasks");
                entity.Property(u => u.PreventAutoCreateTask).HasColumnName("PreventAutoCreateTask");
                entity.Property(u => u.ResetToken).HasColumnName("ResetToken");
                entity.Property(u => u.ResetTokenExpiry).HasColumnName("ResetTokenExpiry");
            });

           
            modelBuilder.Entity<IssueCategory>(entity =>
            {
                entity.HasKey(ic => ic.CategoryId);
                entity.ToTable("IssueCategories");
            });

           
            modelBuilder.Entity<IssuePriority>(entity =>
            {
                entity.HasKey(ip => ip.PriorityId);
                entity.ToTable("IssuePriorities");
            });

            
            modelBuilder.Entity<IssueStatus>(entity =>
            {
                entity.HasKey(is_ => is_.StatusId);
                entity.ToTable("IssueStatuses");
            });

           
            modelBuilder.Entity<IssueType>(entity =>
            {
                entity.HasKey(it => it.Id);
                entity.ToTable("IssueTypes");
            });

           
            modelBuilder.Entity<Issue>(entity =>
            {
                entity.HasKey(i => i.IssueId);
                entity.ToTable("Issues");
                entity.Property(i => i.CompanyId).HasColumnName("CompanyId");
            });

            
            modelBuilder.Entity<Solution>(entity =>
            {
                entity.HasKey(s => s.SolutionId);
                entity.ToTable("Solutions");
            });

            
            modelBuilder.Entity<SolutionComponent>(entity =>
            {
                entity.HasKey(sc => sc.ComponentId);
                entity.ToTable("SolutionComponents");
            });

            // ===== Note =====
            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(n => n.NoteId);
                entity.ToTable("Notes");
            });

            
            modelBuilder.Entity<FileAttachment>(entity =>
            {
                entity.HasKey(f => f.FileId);
                entity.ToTable("FileAttachments");
            });

            
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(c => c.CommentId);
                entity.ToTable("Comments");
            });

            
            modelBuilder.Entity<Organisation>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.ToTable("Organisations");
            });

            modelBuilder.Entity<Building>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.ToTable("Buildings");
            });

            modelBuilder.Entity<Tenancy>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.ToTable("Tenancies");
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.ToTable("Suppliers");
            });

            modelBuilder.Entity<ContractorType>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.ToTable("ContractorTypes");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}