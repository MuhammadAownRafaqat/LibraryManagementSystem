using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories;

public class LoanRepository : Repository<Loan>, ILoanRepository
{
    public LoanRepository(LibraryDbContext context) : base(context) { }

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        => await _dbSet.Include(l => l.Book).Include(l => l.Member)
            .Where(l => l.ReturnedOn == null).ToListAsync();

    public async Task<IEnumerable<Loan>> GetLoansForMemberAsync(int memberId)
        => await _dbSet.Include(l => l.Book)
            .Where(l => l.MemberId == memberId)
            .OrderByDescending(l => l.BorrowedOn)
            .ToListAsync();

    public async Task<Loan?> GetWithDetailsAsync(int id)
        => await _dbSet.Include(l => l.Book).Include(l => l.Member)
            .FirstOrDefaultAsync(l => l.Id == id);
}
