using LibraryApi.Models;

namespace LibraryApi.Repositories;

public interface ILoanRepository : IRepository<Loan>
{
    Task<IEnumerable<Loan>> GetActiveLoansAsync();
    Task<IEnumerable<Loan>> GetLoansForMemberAsync(int memberId);
    Task<Loan?> GetWithDetailsAsync(int id);
}
