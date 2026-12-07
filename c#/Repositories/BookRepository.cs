using CleanArchitecture.Models;
using CleanArchitecture.Interfaces;

namespace CleanArchitecture.Repositories;

public class BookRepository : IRepository<Book>
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await Task.FromResult(_books.AsEnumerable());
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
    }

    public async Task<Book> AddAsync(Book entity)
    {
        entity.Id = _nextId++;
        _books.Add(entity);
        return await Task.FromResult(entity);
    }

    public async Task<Book> UpdateAsync(Book entity)
    {
        var existingBook = _books.FirstOrDefault(b => b.Id == entity.Id);
        if (existingBook != null)
        {
            existingBook.Title = entity.Title;
            existingBook.Author = entity.Author;
            existingBook.ISBN = entity.ISBN;
            existingBook.Price = entity.Price;
            existingBook.PageCount = entity.PageCount;
            existingBook.Genre = entity.Genre;
            existingBook.PublishDate = entity.PublishDate;
            existingBook.IsAvailable = entity.IsAvailable;
        }
        return await Task.FromResult(existingBook ?? entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book != null)
        {
            _books.Remove(book);
            return await Task.FromResult(true);
        }
        return await Task.FromResult(false);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await Task.FromResult(_books.Any(b => b.Id == id));
    }
}
