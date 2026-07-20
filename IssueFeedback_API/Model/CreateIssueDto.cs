namespace IssueFeedback_API.Model
{
    public class CreateIssueDto
    {
        public string IssueTitle { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public int? IssueTypeId { get; set; }
        public int? IssueStatusId { get; set; }
        public int? IssuePriorityId { get; set; }
        public int? IssueCategoryId { get; set; }
        public int? SolutionId { get; set; }
        public int? SolutionComponentId { get; set; }
        public bool IsPublic { get; set; } = true;
        public string? PageUrl { get; set; }
        public string? IssueUrl { get; set; }
    }
}