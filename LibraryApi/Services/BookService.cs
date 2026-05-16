using LibraryApi.DTOs;
using LibraryApi.Models;
using LibraryApi.Repositories;

namespace LibraryApi.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllAsync();
    Task<BookDto?> GetByIdAsync(int id);
    Task<IEnumerable<BookDto>> SearchAsync(string? title, string? author);
    Task<BookDto> CreateAsync(CreateBookDto dto);
    Task<bool> UpdateAsync(int id, UpdateBookDto dto);
    Task<bool> DeleteAsync(int id);
}

public class BookService : IBookService
{
    private readonly IBookRepository _books;

    public BookService(IBookRepository books) => _books = books;

    public async Task<IEnumerable<BookDto>> GetAllAsync()
        => (await _books.GetAllAsync()).Select(Map);

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var book = await _books.GetByIdAsync(id);
        return book is null ? null : Map(book);
    }

    public async Task<IEnumerable<BookDto>> SearchAsync(string? title, string? author)
        => (await _books.SearchAsync(title, author)).Select(Map);

    public async Task<BookDto> CreateAsync(CreateBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Isbn = dto.Isbn,
            PublicationYear = dto.PublicationYear,
            TotalCopies = dto.TotalCopies,
            AvailableCopies = dto.TotalCopies
        };
        await _books.AddAsync(book);
        await _books.SaveChangesAsync();
        return Map(book);
    }

    public async Task<bool> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return false;

        var addedCopies = dto.TotalCopies - book.TotalCopies;
        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Isbn = dto.Isbn;
        book.PublicationYear = dto.PublicationYear;
        book.TotalCopies = dto.TotalCopies;
        book.AvailableCopies = Math.Max(0, book.AvailableCopies + addedCopies);

        _books.Update(book);
        await _books.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return false;
        _books.Remove(book);
        await _books.SaveChangesAsync();
        return true;
    }

    private static BookDto Map(Book b)
        => new(b.Id, b.Title, b.Author, b.Isbn, b.PublicationYear, b.TotalCopies, b.AvailableCopies);
}
