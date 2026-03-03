namespace a;
public interface ILibrary
{
    void AddBook(Book book);
    List<Book> DisplayBooks();
    void UpdateBook(Book book);
    void DeleteBook(int id);
    List<Book> SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
}