// Biblioteca
using Library;

LibrarySystem system = new LibrarySystem();

string fileName = "library.csv";
string directoryPath = @"C:\Files\";

system.VerifyDirectory(directoryPath);
system.SystemLoad(Path.Combine(directoryPath, fileName));

int op;
do
{
    Console.WriteLine("\n-------------------------------");
    Console.WriteLine("Choose an option:" +
        "\n1 - Add Book" +
        "\n2 - List All Books" +
        "\n3 - Edit Book" +
        "\n4 - Remove Book" +
        "\n0 - Exit");
    Console.WriteLine("-------------------------------");
    op = int.Parse(Console.ReadLine() ?? "5");
    Console.WriteLine();

    switch (op)
    {
        case 0:
            Console.WriteLine("\nExiting program...");
            system.SystemSave(Path.Combine(directoryPath, fileName));
            break;
        case 1:
            system.RegisterBook();
            break;
        case 2:
            system.ListBooks();
            break;
        case 3:
            Console.WriteLine(system.EditBook());
            break;
        case 4:
            system.RemoveBook();
            break;
        default:
            Console.WriteLine("\nInvalid option! Try again.");
            break;
    }
} while (op != 0);