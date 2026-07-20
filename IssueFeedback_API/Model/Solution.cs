using System;

namespace IssueFeedback_API.Model
{
    public class Solution
    {
        public int SolutionId { get; set; }
        public string SolutionTitle { get; set; } = string.Empty;
        public string SolutionDescription { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public string? MockupUrl { get; set; }
        public int? ClientAdministratorId { get; set; }
        public Guid SolutionGuid { get; set; }
        public string? EmailAddressNotifications { get; set; }
        public bool IsActive { get; set; }
        public int? TotalEstimate { get; set; }
        public int? RelatedTaskId { get; set; }
        public string? DevelopmentUrl { get; set; }
        public int StatusId { get; set; }
        public bool? StripEndingNumbers { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public string? LinkedURL { get; set; }
    }
}
