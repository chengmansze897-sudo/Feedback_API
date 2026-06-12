namespace IssueFeedback_API.Model
{
    public class CreateCommentDto
    {
        public string Text { get; set; } = string.Empty;
        public bool IsPublic { get; set; } = true;
    }
}
