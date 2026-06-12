namespace IssueFeedback_API.Model
{
    public class IssuePriority
    {
        public int PriorityId { get; set; }
        public string PriorityTitle { get; set; } = string.Empty;
        public string PriorityDescription { get; set; } = string.Empty;
        public string PriorityIcon { get; set; } = string.Empty;
        public string PriorityIcon2 { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }
}
