using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class Matches: AuditEntity
    {
        public DateTime MatchDate { get; set; }
        public MatchFormat Format { get; set; }
        public bool IsRanked { get; set; }

        public int ChallengeId { get; set; } = default!;
        [ValidateNever]
        public Challenges Challenge { get; set; } = default!;

        public int Winner1Id { get; set; } = default!;
        [ValidateNever]
        public Members Winner1 { get; set; } = default!;

        public int? Winner2Id { get; set; }
        [ValidateNever]
        public Members? Winner2 { get; set; }

        public int Loser1Id { get; set; } = default!;
        [ValidateNever]
        public Members Loser1 { get; set; } = default!;

        public int? Loser2Id { get; set; }
        [ValidateNever]
        public Members? Loser2 { get; set; }
    }
}
