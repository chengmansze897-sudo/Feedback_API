using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IssueFeedback_API.Model
{
    [Table("tblPerson")]
    public class User
    {
        [Key]
        [Column("PersonID")]
        public int Id { get; set; }

        [Column("EmailAddress")]
        public string Email { get; set; } = string.Empty;

        [Column("FirstName")]
        public string FirstName { get; set; } = string.Empty;

        [Column("LastName")]
        public string LastName { get; set; } = string.Empty;

        [Column("PasswordHash")]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("Role")]
        public string Role { get; set; } = "Client";

        [Column("CompanyID")]
        public int CompanyId { get; set; } = 1; 

        [Column("createdDate")]
        public DateTime CreatedAt { get; set; }

        [Column("createdByID")]
        public int CreatedById { get; set; } = 1;  

        [Column("AutoCreateTasks")]
        public bool AutoCreateTasks { get; set; } = false;  

        [Column("PreventAutoCreateTask")]
        public bool? PreventAutoCreateTask { get; set; } = false;

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

        [NotMapped]
        public string Name => $"{FirstName} {LastName}";
    }
}
