using Microsoft.EntityFrameworkCore;
using QuanLyCLBPick.Model;
using QuanLyCLBPick.Model.Entity;

public class MemberRepository : Repository<Members>, IMemberRepository
{
    public MemberRepository(PickleballDBContext context) : base(context)
    {
    }

    public async Task<Members?> GetByPhoneAsync(string phone)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.PhoneNumber == phone);
    }
}