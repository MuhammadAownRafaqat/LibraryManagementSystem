namespace LibraryApi.DTOs;

public record LoanDto(int Id, int BookId, string BookTitle, int MemberId, string MemberName, DateTime BorrowedOn, DateTime DueOn, DateTime? ReturnedOn);

public record CreateLoanDto(int BookId, int MemberId, DateTime DueOn);
