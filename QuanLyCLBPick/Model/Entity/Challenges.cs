using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class Challenges : AuditEntity
    {
        public required string CreatorId { get; set; } = default!;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public ChallengFormat Mode { get; set; }
        public string? RewardDescription { get; set; }
        public decimal EntryFee { get; set; }
        public required string Status { get; set; }


        // Navigation property
        [ValidateNever]
        public IdentityUser IdentityUser { get; set; } = default!;
    }
}
