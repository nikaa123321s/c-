namespace CleanArchitecture.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PageCount { get; set; }
    public string Genre { get; set; } = string.Empty;
    public DateTime PublishDate { get; set; }
    public bool IsAvailable { get; set; }
}
