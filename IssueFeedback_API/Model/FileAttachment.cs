using System;

namespace IssueFeedback_API.Model
{
    public class FileAttachment
    {
        public int FileId { get; set; }
        public int ItemId { get; set; }
        public int ObjectTypeId { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string SavedAsFileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
        public int? CreatedById { get; set; }
    }
}