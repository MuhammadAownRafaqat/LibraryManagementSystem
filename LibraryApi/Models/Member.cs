namespace LibraryApi.Models;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime JoinedOn { get; set; } = DateTime.UtcNow;

    public List<Loan> Loans { get; set; } = new();
}
