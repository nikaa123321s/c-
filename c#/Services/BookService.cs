using CleanArchitecture.Models;
using CleanArchitecture.Interfaces;

namespace CleanArchitecture.Services;

public class BookService : IBookService
{
    private readonly IRepository<Book> _repository;

    public BookService(IRepository<Book> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Book ID must be greater than 0.", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        ValidateBook(book);
        return await _repository.AddAsync(book);
    }

    public async Task<Book> UpdateBookAsync(Book book)
    {
        if (book.Id <= 0)
            throw new ArgumentException("Book ID must be greater than 0.", nameof(book.Id));

        ValidateBook(book);

        var exists = await _repository.ExistsAsync(book.Id);
        if (!exists)
            throw new KeyNotFoundException($"Book with ID {book.Id} not found.");

        return await _repository.UpdateAsync(book);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Book ID must be greater than 0.", nameof(id));

        var exists = await _repository.ExistsAsync(id);
        if (!exists)
            throw new KeyNotFoundException($"Book with ID {id} not found.");

        return await _repository.DeleteAsync(id);
    }

    public async Task<bool> BookExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }

    private static void ValidateBook(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            throw new ArgumentException("Book title is required.", nameof(book.Title));

        if (string.IsNullOrWhiteSpace(book.Author))
            throw new ArgumentException("Book author is required.", nameof(book.Author));

        if (string.IsNullOrWhiteSpace(book.ISBN))
            throw new ArgumentException("Book ISBN is required.", nameof(book.ISBN));

        if (book.Price < 0)
            throw new ArgumentException("Book price cannot be negative.", nameof(book.Price));

        if (book.PageCount <= 0)
            throw new ArgumentException("Book page count must be greater than 0.", nameof(book.PageCount));
    }
}
