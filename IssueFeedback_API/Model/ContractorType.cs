namespace IssueFeedback_API.Model
{
    public class ContractorType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public bool Active { get; set; } = true;
    }
}
