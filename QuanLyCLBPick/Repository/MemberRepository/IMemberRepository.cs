using Microsoft.EntityFrameworkCore;
using QuanLyCLBPick.Model;
using QuanLyCLBPick.Model.Entity;

public interface IMemberRepository : IRepository<Members>
{
    Task<Members?> GetByPhoneAsync(string phone);
}
