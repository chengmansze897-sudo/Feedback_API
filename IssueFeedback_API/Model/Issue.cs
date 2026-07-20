namespace IssueFeedback_API.Model
{
    public class Issue
    {
      
        public int IssueId { get; set; }

      
        public string IssueTitle { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public int? SolutionComponentId { get; set; }
        public int IssueTypeId { get; set; }
        public int IssueStatusId { get; set; }
        public int IssuePriorityId { get; set; }
        public int IssueCategoryId { get; set; }
        public int? EstimateMinutes { get; set; }
        public int? OwnerId { get; set; }
        public int CreatedById { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? IssueResolutionId { get; set; }
        public int? RaisedById { get; set; }
        public bool IsPublic { get; set; }
        public bool IsCritical { get; set; }
        public string IssueUrl { get; set; } = string.Empty;
        public string PageUrl { get; set; } = string.Empty;
        public string BrowserWidth { get; set; } = string.Empty;
        public string BrowserHeight { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public DateTime? LastActivityDate { get; set; }
        public int? SolutionId { get; set; }
        public int? UserId { get; set; }
        public int? CompanyId { get; set; }

        
        public IssueType? IssueType { get; set; }
        public IssueStatus? IssueStatus { get; set; }
        public IssuePriority? IssuePriority { get; set; }
        public IssueCategory? IssueCategory { get; set; }
        public Solution? Solution { get; set; }
        public SolutionComponent? SolutionComponent { get; set; }
        public User? User { get; set; }

     
        public int? OrganisationId { get; set; }
        public int? BuildingId { get; set; }
        public int? TenancyId { get; set; }
        public int? SupplierId { get; set; }
        public int? ContractorTypeId { get; set; }
        public string IssueNumber { get; set; } = string.Empty;
        public string Urgency { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string CustomDataJson { get; set; } = "{}";
        public DateTime? CompletedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
    }
}