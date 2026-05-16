using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Repositories;

namespace LibraryApi.Services;

public interface ILoanService
{
    Task<IEnumerable<LoanDto>> GetAllAsync();
    Task<IEnumerable<LoanDto>> GetActiveAsync();
    Task<IEnumerable<LoanDto>> GetForMemberAsync(int memberId);
    Task<LoanDto?> GetByIdAsync(int id);
    Task<(bool Ok, string? Error, LoanDto? Loan)> BorrowAsync(CreateLoanDto dto);
    Task<(bool Ok, string? Error)> ReturnAsync(int loanId);
}

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loans;
    private readonly IBookRepository _books;
    private readonly IMemberRepository _members;

    public LoanService(ILoanRepository loans, IBookRepository books, IMemberRepository members)
    {
        _loans = loans;
        _books = books;
        _members = members;
    }

    public async Task<IEnumerable<LoanDto>> GetAllAsync()
        => (await _loans.GetAllAsync()).Select(Map);

    public async Task<IEnumerable<LoanDto>> GetActiveAsync()
        => (await _loans.GetActiveLoansAsync()).Select(Map);

    public async Task<IEnumerable<LoanDto>> GetForMemberAsync(int memberId)
        => (await _loans.GetLoansForMemberAsync(memberId)).Select(Map);

    public async Task<LoanDto?> GetByIdAsync(int id)
    {
        var loan = await _loans.GetWithDetailsAsync(id);
        return loan is null ? null : Map(loan);
    }

    public async Task<(bool Ok, string? Error, LoanDto? Loan)> BorrowAsync(CreateLoanDto dto)
    {
        var book = await _books.GetByIdAsync(dto.BookId);
        if (book is null) return (false, "Book not found", null);
        if (book.AvailableCopies <= 0) return (false, "No copies available", null);

        var member = await _members.GetByIdAsync(dto.MemberId);
        if (member is null) return (false, "Member not found", null);

        var loan = new Loan
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowedOn = DateTime.UtcNow,
            DueOn = dto.DueOn
        };

        book.AvailableCopies -= 1;
        _books.Update(book);
        await _loans.AddAsync(loan);
        await _loans.SaveChangesAsync();

        var withDetails = await _loans.GetWithDetailsAsync(loan.Id);
        return (true, null, withDetails is null ? null : Map(withDetails));
    }

    public async Task<(bool Ok, string? Error)> ReturnAsync(int loanId)
    {
        var loan = await _loans.GetByIdAsync(loanId);
        if (loan is null) return (false, "Loan not found");
        if (loan.ReturnedOn is not null) return (false, "Loan already returned");

        loan.ReturnedOn = DateTime.UtcNow;
        var book = await _books.GetByIdAsync(loan.BookId);
        if (book is not null)
        {
            book.AvailableCopies += 1;
            _books.Update(book);
        }
        _loans.Update(loan);
        await _loans.SaveChangesAsync();
        return (true, null);
    }

    private static LoanDto Map(Loan l) => new(
        l.Id,
        l.BookId,
        l.Book?.Title ?? string.Empty,
        l.MemberId,
        l.Member?.FullName ?? string.Empty,
        l.BorrowedOn,
        l.DueOn,
        l.ReturnedOn);
}
