namespace IssueFeedback_API.Model
{
    public class IssueStatus
    {
        public int StatusId { get; set; }
        public string StatusTitle { get; set; } = string.Empty;
        public string StatusDescription { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
