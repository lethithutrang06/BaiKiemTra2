using QuanLyCLBPick.Service.Constant;

namespace QuanLyCLBPick.Service.MemberService.DTO
{
    public class SearchMembersDTO : SearchBase
    {
        public string? FullName { get; set; }
        public DateTime? DOBFrom { get; set; }
        public DateTime? DOBTo { get; set; }
        public string? PhoneNumber { get; set; }
        public double? RankLevel { get; set; }
        public string? Status { get; set; }
    }
}
