using LibraryApi.Models;

namespace LibraryApi.Repositories;

public interface IBookRepository : IRepository<Book>
{
    Task<IEnumerable<Book>> SearchAsync(string? title, string? author);
    Task<Book?> GetByIsbnAsync(string isbn);
}
