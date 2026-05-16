using LibraryApi.Models;

namespace LibraryApi.Repositories;

public interface IMemberRepository : IRepository<Member>
{
    Task<Member?> GetByEmailAsync(string email);
}
