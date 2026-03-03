namespace a;
public class Library : ILibrary
{
    private List<Book> _books = new List<Book>();

    public void AddBook(Book book)
    {
        _books.Add(book);
    }

    public List<Book> DisplayBooks()
    {
       return _books;
    }

    public void UpdateBook(Book book)
    {
        foreach (var item in _books)
        {
            if (item.Id == book.Id)
            {
                item.Title = book.Title;
                item.Author = book.Author;
                return;
            }
        }
    }
    public void DeleteBook(int id)
    {
        var book = _books.Find(b => b.Id == id);

        if (book != null)
        {
            _books.Remove(book);
        }
        else
        {
            Console.WriteLine("Not");

        }
    }
    public List<Book> SearchByAuthor(string author)
    {
        var searchAuthor = _books.Where(book => book.Author.ToLower().Contains(author.ToLower())).ToList();
        return searchAuthor;
    }

    public List<Book> SearchByTitle(string title)
    {
        var searchTitle = _books.Where(book => book.Title.ToLower().Contains(title.ToLower())).ToList();
        return searchTitle;
    }
}