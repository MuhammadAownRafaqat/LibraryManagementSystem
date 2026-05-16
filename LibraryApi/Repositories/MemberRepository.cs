using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories;

public class MemberRepository : Repository<Member>, IMemberRepository
{
    public MemberRepository(LibraryDbContext context) : base(context) { }

    public async Task<Member?> GetByEmailAsync(string email)
        => await _dbSet.FirstOrDefaultAsync(m => m.Email == email);
}
