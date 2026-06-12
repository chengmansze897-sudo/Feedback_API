using System;

namespace IssueFeedback_API.Model
{
    public class Note
    {
        public int NoteId { get; set; }
        public string NoteText { get; set; } = string.Empty;
        public int? ObjectTypeId { get; set; }
        public int? ObjectId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedById { get; set; }
        public bool IsPublic { get; set; }
    }
}