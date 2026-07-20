namespace IssueFeedback_API.Model
{
    public class IssueType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool RequiresContractorType { get; set; }
        public int? DefaultContractorTypeId { get; set; }
        public string CustomFieldsJson { get; set; } = "[]";
        public bool Active { get; set; } = true;
    }
}
