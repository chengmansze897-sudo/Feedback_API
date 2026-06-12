namespace IssueFeedback_API.Model
{
    public class IssueCategory
    {
        public int CategoryId { get; set; }
        public string CategoryTitle { get; set; } = string.Empty;
        public string CategoryDescription { get; set; } = string.Empty;
    }
}
