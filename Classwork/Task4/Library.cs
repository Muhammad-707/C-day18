
public class Library
{
    public string Name { get; set; } = "";
    List<Book> books = new List<Book>();

    public Library()
    {
        
    }
    public Library(string name)
    {
        Name = name;
    }

    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void RemoveBook(Book book)
    {
        books.Remove(book);
    }

    public void SearchBook(string title)
    {
        foreach (var book in books)
        {
            if (book.Title.ToLower().Contains(title.ToLower()))
            {
                System.Console.WriteLine($"Found: {book.Title} by {book.Author} ({book.PublicationYear})");
                return;
            }
        }
        System.Console.WriteLine("No book found.");
    }

}


