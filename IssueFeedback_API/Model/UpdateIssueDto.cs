namespace IssueFeedback_API.Model
{
    public class UpdateIssueDto
    {
        public string? IssueTitle { get; set; }
        public string? IssueDescription { get; set; }
        public int? IssueTypeId { get; set; }
        public int? IssueStatusId { get; set; }
        public int? IssuePriorityId { get; set; }
        public int? IssueCategoryId { get; set; }
        public int? SolutionId { get; set; }
        public bool? IsPublic { get; set; }
    }
}