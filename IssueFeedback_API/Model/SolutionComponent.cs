using System;

namespace IssueFeedback_API.Model
{
    public class SolutionComponent
    {
        public int ComponentId { get; set; }
        public string ComponentTitle { get; set; } = string.Empty;
        public string? ComponentUrl { get; set; }
        public string? ComponentMockupPageName { get; set; }
        public string? ComponentDescription { get; set; }
        public int? ComponentTypeId { get; set; }
        public int SolutionId { get; set; }
        public int? ParentId { get; set; }
        public DateTime? CreatedDate { get; set; }

  
        public Solution Solution { get; set; }
    }
}