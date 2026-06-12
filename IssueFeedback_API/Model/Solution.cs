namespace IssueFeedback_API.Model
{
    public class Solution
    {
        public int SolutionId { get; set; }      
        public string SolutionTitle { get; set; } = string.Empty;
        public string SolutionDescription { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public bool IsActive { get; set; }
    }
}
