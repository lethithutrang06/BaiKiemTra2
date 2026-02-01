using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QuanLyCLBPick.Model.Entity;
using QuanLyCLBPick.Service.Constant;
using QuanLyCLBPick.Service.MemberService.DTO;
using System.Security.Claims;

namespace QuanLyCLBPick.Pages.MembersPage
{
    public class IndexModel : PageModel
    {
        private readonly IMemberService _memberService;

        public IndexModel(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public PagenationBase<MemberDTO> Members { get; set; } = new();

        [BindProperty]
        public MemberCreateVM Member { get; set; } = new();

        public class MemberCreateVM
        {
            public int? Id { get; set; } = default!;
            public string FullName { get; set; } = default!;
            public DateTime DOB { get; set; }
            public DateTime JoinDate { get; set; }
            public double RankLevel { get; set; }
            public string Status { get; set; }
            public string? PhoneNumber { get; set; }
        }

        [BindProperty(SupportsGet = true)]
        public SearchMembersDTO Search { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public List<string> ListStatus { get; set; } = new();

        public int TotalPages { get; set; }
        public List<int?> PagesToShow { get; set; } = new();

        public void OnGet()
        {
            var allowedSizes = new[] { 10, 20, 50, 100 };
            if (!allowedSizes.Contains(Search.PageSize))
                Search.PageSize = 10;

            if (Search.PageNumber <= 0)
                Search.PageNumber = 1;

            ListStatus = new List<string>
                {
                    Status.Active,
                    Status.Inactive
                };

            Members = _memberService.GetPageNation(Search);

            var count = Members.TotalCount;
            TotalPages = (int)Math.Ceiling(count / (double)Members.PageSize);

            BuildPagination();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var member = new Members
            {
                FullName = Member.FullName,
                DOB = Member.DOB,
                PhoneNumber = Member.PhoneNumber,
                IdentityUserId = userId!,
                Status = Member.Status,
                RankLevel = Member.RankLevel,
                JoinDate = Member.JoinDate
            };

            await _memberService.CreateAsync(member);
            return RedirectToPage("Index");
        }
        public JsonResult OnGetDetail(int id)
        {
            var data = _memberService.GetDetail(id);
            return new JsonResult(data);
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            if (Member.Id != null)
            {
                var entity = await _memberService.GetByIdAsync(Member.Id);

                entity.FullName = Member.FullName;
                entity.DOB = Member.DOB;
                entity.PhoneNumber = Member.PhoneNumber;
                entity.JoinDate = Member.JoinDate;
                entity.RankLevel = Member.RankLevel;
                entity.Status = Member.Status;

                await _memberService.UpdateAsync(entity);
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _memberService.DeleteAsync(id);
            return RedirectToPage();
        }


        private void BuildPagination()
        {
            PagesToShow.Clear();

            if (TotalPages <= 0) return;

            var pages = new SortedSet<int>();

            AddPageIfValid(pages, 1);
            AddPageIfValid(pages, 2);

            AddPageIfValid(pages, TotalPages);
            AddPageIfValid(pages, TotalPages - 1);

            for (int i = Search.PageNumber - 2; i <= Search.PageNumber + 2; i++)
                AddPageIfValid(pages, i);

            int? prev = null;

            foreach (var p in pages)
            {
                if (prev != null && p - prev > 1)
                    PagesToShow.Add(null);

                PagesToShow.Add(p);
                prev = p;
            }
        }

        private void AddPageIfValid(SortedSet<int> pages, int page)
        {
            if (page >= 1 && page <= TotalPages)
                pages.Add(page);
        }
    }
}
