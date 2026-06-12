namespace IssueFeedback_API.Model
{
    public class SolutionComponent
    {
        public int ComponentId { get; set; }      
        public string ComponentTitle { get; set; } = string.Empty;
        public int SolutionId { get; set; }
        public string? ComponentUrl { get; set; }
        public string? ComponentDescription { get; set; }
    }
}
