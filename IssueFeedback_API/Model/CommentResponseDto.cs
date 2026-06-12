namespace IssueFeedback_API.Model
{
    public class CommentResponseDto
    {
        public int CommentId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int IssueId { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsPublic { get; set; }
    }
}
