using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class TransactionCategories: AuditEntity
    {
        public required string CategoryName { get; set; }
        public required string Type { get; set; }
    }
}
