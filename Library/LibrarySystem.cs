namespace Library;

public class LibrarySystem
{
    public List<Book> Books = [];

    public void VerifyDirectory(string directoryPath)
    {
        try
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.StackTrace);
            Console.WriteLine(ex.Message);
        }
    }

    public void SystemLoad(string filePath)
    {
        try
        {
            StreamReader sr = new(filePath);
            using (sr)
            {
                string[] lines = sr.ReadToEnd().Split('\n');
                string[] variables = new string[3];
                for (int i = 0; i < lines.Length; i++)
                {
                    if (String.IsNullOrWhiteSpace(lines[i]))
                    {
                        continue;
                    }
                    else
                    {
                        variables = lines[i].Split(';');
                        this.Books.Add(new Book(variables[0], variables[1], variables[2]));
                    }
                }
                sr.Close();
            }
        }
        catch
        {
            StreamWriter sw = new(filePath);
            sw.Close();
        }
    }

    public void RegisterBook()
    {
        Console.Write("Insert the book title: ");
        string title = Console.ReadLine() ?? "Book";
        Console.Write("Insert the book author: ");
        string author = Console.ReadLine() ?? "Author";
        Console.Write("Insert the genre of the book: ");
        string genre = Console.ReadLine() ?? "Genre";
        this.Books.Add(new Book(title, author, genre));
    }

    public void ListBooks()
    {
        Console.WriteLine("\t\t\t-=-=- Book List -=-=-");
        foreach (var book in this.Books)
        {
            Console.WriteLine(book);
        }
    }

    private Book? FindBook(string title)
    {
        return this.Books.Find(b => b.Title == title);
    }

    public Book? EditBook()
    {
        Console.Write("Insert the name of the book to be edited: ");
        string title = Console.ReadLine() ?? "";
        Book book = FindBook(title)!;
        if (book is not null)
        {
            Console.WriteLine("Insert the new genre of the book: ");
            string genre = Console.ReadLine() ?? "Genre";
            book.Genre = genre;
            Console.WriteLine("\nBook genre sucessfully updated!");
        }
        else
        {
            Console.WriteLine("\nBook not found!");
        }
        return book;
    }

    public void RemoveBook()
    {
        Console.Write("Insert the name of the book to be removed: ");
        string title = Console.ReadLine() ?? "";
        Book book = FindBook(title)!;
        if (book is not null)
        {
            this.Books.Remove(book);
            Console.WriteLine("\nBook sucessfully removed!");
        }
        else
        {
            Console.WriteLine("\nBook not found!");
        }
    }

    public void SystemSave(string filePath)
    {
        StreamWriter sw = new StreamWriter(filePath);
        using (sw)
        {
            foreach (var book in Books)
            {
                sw.WriteLine($"{book.Title};{book.Author};{book.Genre}");
            }
            sw.Close();
        }
    }
}
