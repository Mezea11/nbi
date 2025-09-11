using LibraryApp;

class Program
{
    private static readonly List<Book> books = new();
    public static void Main(string[] args)
    {
        Console.Clear();
        bool running = true;
        SampleData();

        while (running)
        {
            Console.WriteLine("Welcome to the Library system.");
            Console.WriteLine("1. Add new book");
            Console.WriteLine("2. Filter books (on author)");
            Console.WriteLine("3. Remove book");
            Console.WriteLine("4. Show all books");
            Console.WriteLine("5. Search book by category");
            Console.WriteLine("6. Update book");
            Console.WriteLine("7. Exit");

            switch (Console.ReadLine())
            {
                case "1":
                    AddBook();
                    break;
                case "2":
                    SearchBookByAuthor();
                    break;
                case "3":
                    RemoveBook();
                    break;
                case "4":
                    ShowAllBooks();
                    break;
                case "5":
                    SearchBookByCategory();
                    break;
                case "6":
                    UpdateBook();
                    break;
                case "7":
                    Console.WriteLine("You have chosen exit..");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Wrong input. Please try again:");
                    break;
            }
        }
    }


    private static void AddBook()
    {
        Console.WriteLine("Please insert the title of the book: ");

        Console.Write("Title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Author: ");
        string author = Console.ReadLine() ?? "";

        Console.Write("ISBN: ");
        string isbn = Console.ReadLine() ?? "";

        Console.Write("Category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Amount: ");
        if (!int.TryParse(Console.ReadLine(), out int amount) || amount < 0)
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        // Invoke the method in Book object
        Book newBook = new Book();
        newBook.AddBook(title, author, isbn, category, amount);

        books.Add(newBook);
        Console.WriteLine($"Book: {title} was successfully added!");

    }
    private static void SampleData()
    {
        var samples = new List<Book>();

        Book b1 = new();  b1.AddBook("Dark Book", "Christian", "14231423", "Horror", 9); samples.Add(b1);
        Book b2 = new();  b2.AddBook("Dune", "Frank Herbert", "9780441013593", "Sci-Fi", 5); samples.Add(b2);
        Book b3 = new();  b3.AddBook("Clean Code", "Robert C. Martin", "9780132350884", "Non-Fiction", 4); samples.Add(b3);
        Book b4 = new();  b4.AddBook("The Hobbit", "J.R.R. Tolkien", "9780261103344", "Fantasy", 7); samples.Add(b4);
        Book b5 = new();  b5.AddBook("The Name of the Wind", "Patrick Rothfuss", "9780756404741", "Fantasy", 3); samples.Add(b5);
        Book b6 = new();  b6.AddBook("The Girl with the Dragon Tattoo", "Stieg Larsson", "9780307454546", "Mystery", 6); samples.Add(b6);
        Book b7 = new();  b7.AddBook("Atomic Habits", "James Clear", "9780735211292", "Self-Help", 8); samples.Add(b7);
        Book b8 = new();  b8.AddBook("1984", "George Orwell", "9780451524935", "Dystopian", 5); samples.Add(b8);
        Book b9 = new();  b9.AddBook("Pride and Prejudice", "Jane Austen", "9780141439518", "Romance", 2); samples.Add(b9);
        Book b10 = new(); b10.AddBook("The Shining", "Stephen King", "9780307743657", "Horror", 4); samples.Add(b10);
        Book b11 = new(); b11.AddBook("harry potter and the philosopher's stone", "j.k. rowling", "9780747532699", "Fantasy", 10); samples.Add(b11); // lower-case to test normalization
        Book b12 = new(); b12.AddBook("Sapiens", "Yuval Noah Harari", "9780062316097", "History", 3); samples.Add(b12);

        books.AddRange(samples);
    }

    private static void SearchBookByAuthor()
    {
        Console.WriteLine("Insert the name of the author you would like to search up: ");
        string input = Console.ReadLine() ?? "";
        int index = -1;        
        for (int i = 0; i < books.Count; i++)
        {   
            // if string input equals string at index i (on author), then print all books by that author 
            if (string.Equals(books[i].Author, input, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Author: {books[i].Author} has written: {books[i].Title}");
                index = i;
            }
        }
        if (index == -1)
        {
            Console.WriteLine("There is no author in our library with that name. Please try again.");
        }
    }

    private static void RemoveBook()
    {
        Console.WriteLine("Enter the title of the book you wish to remove: ");
        string input = Console.ReadLine() ?? "";

        for (int i = 0; i < books.Count; i++)
        {
            if (books[i].Title.ToLower() == input.ToLower())
            {
                books.RemoveAt(i);
                Console.WriteLine("Book was successfully removed.");
            }
        }

    }

        private static void ShowAllBooks()
    {
        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. Title: {books[i].Title} | Author: {books[i].Author} | ISBN number: {books[i].Isbn} | Category: {books[i].Category} | Amount: {books[i].Amount}");
        }
    }

    private static void SearchBookByCategory()
    {
        Console.Write("Category: ");
        string input = Console.ReadLine() ?? "";

        int index = -1;

        for (int i = 0; i < books.Count; i++)
        {
            if (string.Equals(books[i].Category, input, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{books[i].Title} ({books[i].Author})");
                index = i;
            }
        }

        if (index == -1)
            Console.WriteLine("No categories match what you searched for.");
    }




    private static void UpdateBook()
    {
        Console.WriteLine("Insert the name of the book you wish to update: ");
        string search = Console.ReadLine() ?? "";
        int index = -1; // set to -1, means not found yet

        for (int i = 0; i < books.Count; i++)
        {
            // Loop through all books and get first match, case-sense check with string comparison method
            if (string.Equals(books[i].Title, search, StringComparison.OrdinalIgnoreCase))
            
                index = i; // get first match in [i] and store in [index]
                break; // break for loop at first match 
            
        }
        
           if (index == -1) // fallback for no book found
            {
                System.Console.WriteLine("No book with that title exists.");
                return;
            }

            System.Console.WriteLine("Insert what you would like to update in the book:");
            System.Console.WriteLine("1. Title");
            System.Console.WriteLine("2. Author");
            System.Console.WriteLine("3. ISBN");
            System.Console.WriteLine("4. Category");
            System.Console.WriteLine("5. Amount");


            string choice = Console.ReadLine();
            System.Console.WriteLine("Enter your information:");

            if (choice == "5")
            {
                Console.Write("New amount:");
                if (!int.TryParse(Console.ReadLine(), out int newAmount) || newAmount < 0) // try to parse input to int and check if its less than 0
                {
                    System.Console.WriteLine("Invalid amount.");
                }
                books[index].Amount = newAmount; // if condition is met, we set amount to input (amt)
                Console.WriteLine("Amount updated");
            }

            string newInput = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrEmpty(newInput))
            {
                System.Console.WriteLine("Invalid value.");
                return;
            }
            

            switch (choice)
        {
            case "1":
                books[index].Title = newInput;
                break;
            case "2":
                books[index].Author = newInput;
                break;
            case "3":
                books[index].Isbn = newInput;
                break;
            case "4":
                books[index].Category = newInput;
                break;

            default:
                System.Console.WriteLine("Unknown option");
                break;
        }
            
            System.Console.WriteLine($"Updated book information on book: {books[index]}");
    } 
}