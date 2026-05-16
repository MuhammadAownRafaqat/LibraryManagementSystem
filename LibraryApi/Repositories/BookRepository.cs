using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories;

public class BookRepository : Repository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context) { }

    public async Task<IEnumerable<Book>> SearchAsync(string? title, string? author)
    {
        var query = _dbSet.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(b => b.Title.Contains(title));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(b => b.Author.Contains(author));

        return await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<Book?> GetByIsbnAsync(string isbn)
        => await _dbSet.FirstOrDefaultAsync(b => b.Isbn == isbn);
}
