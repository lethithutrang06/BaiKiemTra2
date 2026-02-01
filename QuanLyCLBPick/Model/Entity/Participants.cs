using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class Participants: AuditEntity
    {
        public int ChallengeId { get; set; } = default!;
        public int MemberId { get; set; } = default!;

        public Challenges Challenges { get; set; } = default!;
        [ValidateNever]
        public Members Members { get; set; } = default!;
    }
}
