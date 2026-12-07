using CleanArchitecture.Models;
using CleanArchitecture.Interfaces;
using CleanArchitecture.Repositories;
using CleanArchitecture.Services;

// Setup Dependency Injection
IRepository<Book> repository = new BookRepository();
IBookService bookService = new BookService(repository);

// Display menu
await RunApplicationAsync(bookService);

async Task RunApplicationAsync(IBookService service)
{
    while (true)
    {
        Console.WriteLine("\n=== Book Store Management System ===");
        Console.WriteLine("1. Display all books");
        Console.WriteLine("2. Get book by ID");
        Console.WriteLine("3. Add new book");
        Console.WriteLine("4. Update book");
        Console.WriteLine("5. Delete book");
        Console.WriteLine("6. Exit");
        Console.Write("Choose an option: ");

        string choice = Console.ReadLine() ?? "";

        try
        {
            switch (choice)
            {
                case "1":
                    await DisplayAllBooksAsync(service);
                    break;
                case "2":
                    await GetBookByIdAsync(service);
                    break;
                case "3":
                    await AddNewBookAsync(service);
                    break;
                case "4":
                    await UpdateBookAsync(service);
                    break;
                case "5":
                    await DeleteBookAsync(service);
                    break;
                case "6":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

async Task DisplayAllBooksAsync(IBookService service)
{
    var books = await service.GetAllBooksAsync();
    if (!books.Any())
    {
        Console.WriteLine("No books available.");
        return;
    }

    Console.WriteLine("\n=== All Books ===");
    foreach (var book in books)
    {
        PrintBook(book);
    }
}

async Task GetBookByIdAsync(IBookService service)
{
    Console.Write("Enter book ID: ");
    if (int.TryParse(Console.ReadLine() ?? "", out int id))
    {
        var book = await service.GetBookByIdAsync(id);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else
        {
            Console.WriteLine("\n=== Book Details ===");
            PrintBook(book);
        }
    }
    else
    {
        Console.WriteLine("Invalid ID format.");
    }
}

async Task AddNewBookAsync(IBookService service)
{
    Console.WriteLine("\n=== Add New Book ===");

    var book = new Book();

    Console.Write("Title: ");
    book.Title = Console.ReadLine() ?? "";

    Console.Write("Author: ");
    book.Author = Console.ReadLine() ?? "";

    Console.Write("ISBN: ");
    book.ISBN = Console.ReadLine() ?? "";

    Console.Write("Price: ");
    if (decimal.TryParse(Console.ReadLine() ?? "", out decimal price))
        book.Price = price;

    Console.Write("Page Count: ");
    if (int.TryParse(Console.ReadLine() ?? "", out int pageCount))
        book.PageCount = pageCount;

    Console.Write("Genre: ");
    book.Genre = Console.ReadLine() ?? "";

    Console.Write("Publish Date (yyyy-MM-dd): ");
    if (DateTime.TryParse(Console.ReadLine() ?? "", out DateTime publishDate))
        book.PublishDate = publishDate;

    book.IsAvailable = true;

    var createdBook = await service.CreateBookAsync(book);
    Console.WriteLine($"Book added successfully with ID: {createdBook.Id}");
}

async Task UpdateBookAsync(IBookService service)
{
    Console.Write("Enter book ID to update: ");
    if (int.TryParse(Console.ReadLine() ?? "", out int id))
    {
        var book = await service.GetBookByIdAsync(id);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        Console.WriteLine("\n=== Update Book ===");

        Console.Write($"Title ({book.Title}): ");
        string? newTitle = Console.ReadLine();
        if (!string.IsNullOrEmpty(newTitle))
            book.Title = newTitle;

        Console.Write($"Author ({book.Author}): ");
        string? newAuthor = Console.ReadLine();
        if (!string.IsNullOrEmpty(newAuthor))
            book.Author = newAuthor;

        Console.Write($"Price ({book.Price}): ");
        if (decimal.TryParse(Console.ReadLine() ?? "", out decimal newPrice))
            book.Price = newPrice;

        Console.Write($"Available (y/n) [{(book.IsAvailable ? "y" : "n")}]: ");
        string? availableInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(availableInput))
            book.IsAvailable = availableInput.ToLower() == "y";

        await service.UpdateBookAsync(book);
        Console.WriteLine("Book updated successfully.");
    }
    else
    {
        Console.WriteLine("Invalid ID format.");
    }
}

async Task DeleteBookAsync(IBookService service)
{
    Console.Write("Enter book ID to delete: ");
    if (int.TryParse(Console.ReadLine() ?? "", out int id))
    {
        bool deleted = await service.DeleteBookAsync(id);
        if (deleted)
        {
            Console.WriteLine("Book deleted successfully.");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }
    else
    {
        Console.WriteLine("Invalid ID format.");
    }
}

void PrintBook(Book book)
{
    Console.WriteLine($"ID: {book.Id}");
    Console.WriteLine($"Title: {book.Title}");
    Console.WriteLine($"Author: {book.Author}");
    Console.WriteLine($"ISBN: {book.ISBN}");
    Console.WriteLine($"Price: ${book.Price}");
    Console.WriteLine($"Pages: {book.PageCount}");
    Console.WriteLine($"Genre: {book.Genre}");
    Console.WriteLine($"Published: {book.PublishDate:yyyy-MM-dd}");
    Console.WriteLine($"Available: {(book.IsAvailable ? "Yes" : "No")}");
    Console.WriteLine();
