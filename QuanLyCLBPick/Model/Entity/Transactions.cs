using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class Transactions : AuditEntity
    {
        public string? TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        // FK tới 185_TransactionCategories
        public int CategoryId { get; set; } = default!;

        // Navigation property
        [ValidateNever]
        public TransactionCategories TransactionCategories { get; set; } = default!;
    }
}
