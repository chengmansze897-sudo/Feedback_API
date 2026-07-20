namespace IssueFeedback_API.Model
{
    public class Comment
    {
        public int CommentId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int IssueId { get; set; }
        public int CreatedById { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsPublic { get; set; }

        // 导航属性（改成可空）
        public Issue? Issue { get; set; }
        public User? CreatedBy { get; set; }
    }
}
