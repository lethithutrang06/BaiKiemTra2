using Microsoft.AspNetCore.Identity;
using QuanLyCLBPick.Model.Entity;
using QuanLyCLBPick.Service.Constant;
using QuanLyCLBPick.Service.MemberService.DTO;

public class MemberService : BaseService<Members>, IMemberService
{
    private readonly IMemberRepository _memberRepo;

    public MemberService(
        IMemberRepository memberRepo,
        IHttpContextAccessor httpContextAccessor
    ) : base(memberRepo, httpContextAccessor)
    {
        _memberRepo = memberRepo;
    }

    public async Task<Members?> GetByPhoneAsync(string phone)
    {
        return await _memberRepo.GetByPhoneAsync(phone);
    }

    public MemberDetail GetDetail(int Id)
    {
        var member = _memberRepo.GetAllQueryable()
            .Where(x => x.Id == Id && !x.IsDeleted)
            
            .Select(x => new MemberDetail
            {
                FullName = x.FullName,
                DOB = x.DOB.ToString("dd/MM/yyyy"),
                PhoneNumber = x.PhoneNumber,
                JoinDate = x.JoinDate!= null? x.JoinDate.Value.ToString("dd/MM/yyyy"):"",
                RankLevel = x.RankLevel,
                Status = x.Status,
                CreateBy = x.IdentityUser.UserName
            })
            .FirstOrDefault();

        return member!;
    }

    public PagenationBase<MemberDTO> GetPageNation(SearchMembersDTO searchModel)
    {
        var query = _memberRepo.GetAllQueryable().Where(x => !x.IsDeleted).Select(x => new MemberDTO
        {
            Id = x.Id,
            FullName = x.FullName,
            DOB = x.DOB,
            PhoneNumber = x.PhoneNumber,
            JoinDate = x.JoinDate,
            RankLevel = x.RankLevel,
            Status = x.Status
        });

        if (!string.IsNullOrEmpty(searchModel.FullName))
        {
            query = query.Where(m => m.FullName.Contains(searchModel.FullName));
        }

        if (searchModel.DOBFrom.HasValue)
        {
            query = query.Where(m => m.DOB.Date >= searchModel.DOBFrom.Value.Date);
        }
        if (searchModel.DOBTo.HasValue)
        {
            query = query.Where(m => m.DOB.Date <= searchModel.DOBTo.Value.Date);
        }

        if (!string.IsNullOrEmpty(searchModel.PhoneNumber))
        {
            query = query.Where(m => m.PhoneNumber.Contains(searchModel.PhoneNumber));
        }

        if (searchModel.RankLevel.HasValue)
        {
            query = query.Where(m => m.RankLevel == searchModel.RankLevel.Value);
        }

        if (!string.IsNullOrEmpty(searchModel.Status))
        {
            query = query.Where(m => m.Status == searchModel.Status);
        }

        query = query.OrderBy(x => x.Id);

        var data = query
            .Skip((searchModel.PageNumber - 1) * searchModel.PageSize)
            .Take(searchModel.PageSize);

        var result = new PagenationBase<MemberDTO>
        {
            TotalCount = query.Count(),
            Data = data.ToList(),
            PageIndex = searchModel.PageNumber,
            PageSize = searchModel.PageSize
        };
        return result;
    }
}
