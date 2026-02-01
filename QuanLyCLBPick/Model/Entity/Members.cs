using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class Members: AuditEntity
    {
        // FK tới AspNetUsers
        public string IdentityUserId { get; set; } = default!;

        public string FullName { get; set; } = "User";
        public DateTime DOB { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? JoinDate { get; set; }
        public double RankLevel { get; set; } = 1.0;
        public string Status { get; set; } = "Active";

        // Navigation property
        [ValidateNever]
        public IdentityUser IdentityUser { get; set; } = default!;
    }
}
