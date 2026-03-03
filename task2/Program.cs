
using a;

ILibrary books = new Library();

while (true)
{
    Console.WriteLine("Add new book: 1");
    Console.WriteLine("Display all books: 2");
    Console.WriteLine("Update book: 3");
    Console.WriteLine("Delete book: 4");
    Console.WriteLine("Serch book by Author: 5");
    Console.WriteLine("Search book by Title: 6");
    Console.WriteLine("Exit: 0");

    Console.Write("Enter your choice: ");
    var choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 0:
            return;
        case 1:
            AddBook();
            break;
        case 2:
            DisplayBooks();
            break;
        case 3:
            UpdateBook();
            break;
        case 4:
            DeleteBook();
            break;
        default:
            System.Console.WriteLine("Invalid input!");
            break;
    }
}
void AddBook()
{
    System.Console.Write("Enter the title: ");
    var title = Console.ReadLine();

    System.Console.Write("Enter the author: ");
    var author = Console.ReadLine();

    var book = new Book()
    {
        Title = title,
        Author = author
    };

    books.AddBook(book);
}

void DisplayBooks()
{
    var displayBook = books.DisplayBooks();
    foreach (var book in displayBook)
    {
        Console.WriteLine($"{book.Id} {book.Title} {book.Author}");
    }
    Console.WriteLine();
}


void UpdateBook()
{
    System.Console.Write("Enter id to update book: ");
    var id = Convert.ToInt32(Console.ReadLine());

    System.Console.Write("Enter title: ");
    var title = Console.ReadLine();

    System.Console.Write("Enter author: ");
    var author = Console.ReadLine();


    var book = new Book()
    {
        Id = id,
        Title = title,
        Author = author
    };
    books.UpdateBook(book);
}

void DeleteBook()
{
    System.Console.Write("Enter id to delete the book: ");
    var id = Convert.ToInt32(Console.ReadLine());
    books.DeleteBook(id);
}

void SearchByAuthor()
{
    Console.Write("Enter the title to search the book: ");
    var title = Console.ReadLine();

    var filteredtitle = books.SearchByTitle(title);
    foreach (var book in filteredtitle)
    {
        Console.WriteLine($"{book.Id} {book.Title} {book.Author}");
    }
    Console.WriteLine();
}

void SearchByTitle()
{
    System.Console.WriteLine("Enter the Author to searh the book");
    var author = Console.ReadLine();

    var filteredAuthor = books.SearchByAuthor(author);
    foreach (var book in filteredAuthor)
    {
        System.Console.WriteLine($"{book.Id} {book.Author} {book.Title}");
    }
}


