using System;

public class Program
{
    static Book[] books = new Book[100];
    static int bookCount = 0;

    static user[] users = new user[50];
    static int userCount = 0;

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Are you user or librarian");
            Console.WriteLine("1. User");
            Console.WriteLine("2. Librarian");
            int choice = Convert.ToInt16(Console.ReadLine());

            if (choice == 1)
            {
                user.Register(users, ref userCount);
                Console.WriteLine("Do you want to borrow a book? (yes/no)");
                string answer = Console.ReadLine().ToLower();
                if (answer == "yes")
                {
                    users[userCount - 1].Borrow(books, bookCount);
                }
            }
            else if (choice == 2)
            {
                while (true)
                {
                    Console.WriteLine("\n=== Librarian Menu ===");
                    Console.WriteLine("1. Add Book");
                    Console.WriteLine("2. Remove Book");
                    Console.WriteLine("3. Display Books");
                    Console.WriteLine("4. Exit");
                    int libChoice = Convert.ToInt32(Console.ReadLine());

                    if (libChoice == 1)
                        librarian.AddBook(books, ref bookCount);
                    else if (libChoice == 2)
                        librarian.RemoveBook(books, ref bookCount);
                    else if (libChoice == 3)
                        librarian.DisplayBooks(books, bookCount);
                    else
                        break;
                }
            }
        }
    }
}

public class librarian
{
    public int librarianID;
    public string email;
    public string Name;

    public librarian(int librarianID, string email, string name)
    {
        this.librarianID = librarianID;
        this.email = email;
        Name = name;
    }

    public static void AddBook(Book[] books, ref int bookCount)
    {
        Console.Write("Enter title: ");
        string title = Console.ReadLine();

        Console.Write("Enter author: ");
        string author = Console.ReadLine();

        books[bookCount] = new Book(title, author, true);
        bookCount++;

        Console.WriteLine("Book added successfully.");
    }

    public static void RemoveBook(Book[] books, ref int bookCount)
    {
        Console.Write("Enter title to remove: ");
        string title = Console.ReadLine();

        for (int i = 0; i < bookCount; i++)
        {
            if (books[i].Title == title)
            {
                for (int j = i; j < bookCount - 1; j++)
                {
                    books[j] = books[j + 1];
                }
                books[bookCount - 1] = null;
                bookCount--;
                Console.WriteLine("Book removed.");
                return;
            }
        }
        Console.WriteLine("Book not found.");
    }

    public static void DisplayBooks(Book[] books, int bookCount)
    {
        Console.WriteLine("\nBooks in Library:");
        for (int i = 0; i < bookCount; i++)
        {
            Console.WriteLine($"Title: {books[i].Title}, Author: {books[i].Author}, Available: {books[i].IsAvailable}");
        }
    }
}

public class Book
{
    public string Title;
    public string Author;
    public bool IsAvailable;

    public Book(string title, string author, bool isAvailable)
    {
        Title = title;
        Author = author;
        IsAvailable = isAvailable;
    }
}

public class user
{
    public int UserID;
    public string name;
    public LibraryCard Card;

    public user(int userID, string name, LibraryCard card)
    {
        UserID = userID;
        this.name = name;
        Card = card;
    }

    public static void Register(user[] users, ref int userCount)
    {
        Console.Write("Enter user ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter name: ");
        string name = Console.ReadLine();

        int cardID = 1000 + userCount;
        LibraryCard card = new LibraryCard(cardID, true);

        users[userCount] = new user(id, name, card);
        userCount++;

        Console.WriteLine($"User registered. Library Card ID: {cardID}");
    }

    public void Borrow(Book[] books, int bookCount)
    {
        if (!Card.ISACTIVE)
        {
            Console.WriteLine("Your library card is not active. You cannot borrow books.");
            return;
        }

        Console.Write("Enter the title of the book you want to borrow: ");
        string title = Console.ReadLine();

        for (int i = 0; i < bookCount; i++)
        {
            if (books[i].Title == title && books[i].IsAvailable)
            {
                books[i].IsAvailable = false;
                Console.WriteLine($"You have successfully borrowed '{title}'.");
                return;
            }
        }

        Console.WriteLine("Book not available or does not exist.");
    }
}

public class LibraryCard
{
    public int LibraryCardID;
    public bool ISACTIVE;

    public LibraryCard(int libraryCardID, bool ISACTIVE)
    {
        LibraryCardID = libraryCardID;
        this.ISACTIVE = ISACTIVE;
    }
}
