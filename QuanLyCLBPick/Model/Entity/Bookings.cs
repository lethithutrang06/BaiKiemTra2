
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using QuanLyCLBPick.Model.Common;

namespace QuanLyCLBPick.Model.Entity
{
    public class Bookings: AuditEntity
    {
        public int MemberId { get; set; } = default!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        [ValidateNever]
        public Members Members { get; set; } = default!;
    }
}
