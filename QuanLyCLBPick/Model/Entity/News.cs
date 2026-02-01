using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class News: AuditEntity
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime PostedDate { get; set; }
    }
}
