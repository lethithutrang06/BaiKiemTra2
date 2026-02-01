namespace QuanLyCLBPick.Service.MemberService.DTO
{
    public class MemberDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime DOB { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? JoinDate { get; set; }
        public double RankLevel { get; set; }
        public string Status { get; set; }
    }
}
