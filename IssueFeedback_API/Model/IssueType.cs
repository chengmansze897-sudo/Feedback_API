namespace IssueFeedback_API.Model
{
    public class IssueType
    {
        public int TypeId { get; set; }
        public string TypeTitle { get; set; } = string.Empty;
        public string TypeDescription { get; set; } = string.Empty;
        public string TypeImage { get; set; } = string.Empty;
        public bool? ShowInFeedbackSystem { get; set; }
        public string TypeIcon { get; set; } = string.Empty;
    }
}
