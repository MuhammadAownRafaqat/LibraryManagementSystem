namespace LibraryApi.DTOs;

public record BookDto(int Id, string Title, string Author, string Isbn, int PublicationYear, int TotalCopies, int AvailableCopies);

public record CreateBookDto(string Title, string Author, string Isbn, int PublicationYear, int TotalCopies);

public record UpdateBookDto(string Title, string Author, string Isbn, int PublicationYear, int TotalCopies);
