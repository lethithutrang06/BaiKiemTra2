using QuanLyCLBPick.Model.Entity;
using QuanLyCLBPick.Service.Constant;
using QuanLyCLBPick.Service.MemberService.DTO;

public interface IMemberService : IBaseService<Members>
{
    Task<Members?> GetByPhoneAsync(string phone);
    PagenationBase<MemberDTO> GetPageNation(SearchMembersDTO searchModel);
    MemberDetail GetDetail(int Id);
}