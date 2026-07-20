namespace IssueFeedback_API.Model
{
    public class Tenancy
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int OrganisationId { get; set; }
        public int BuildingId { get; set; }
        public string Level { get; set; } = string.Empty;
        public string LocationDescription { get; set; } = string.Empty;
        public bool Active { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
