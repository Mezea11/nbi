namespace LibraryApp
{
    public class Book
    {

        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Isbn { get; set; } = "";
        public string Category { get; set; } = "";
        public int Amount { get; set; }

        public void AddBook(string title, string author, string isbn, string category, int amount)
        {
            Title = Capitalize(title); // capitalize invoked in constructor
            Author = Capitalize(author);
            Isbn = isbn;
            Category = Capitalize(category);
            Amount = amount;
        }

        // Capitalize first letter in string, set rest of string to lowercase
        // method is invoked in the constructor directly on the data that needs normalization
        // the method checks for null, empty string and whitespace and trims whitespace
        // before adding first char[0] capitalized and concat with rest of string using substring().tolower;
        private string Capitalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input ?? "";

            input = input.Trim();
            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }

        // override to create simple info cell table for book data
        // just like in java!!!!
        public override string ToString()
    => $"{Title} - {Author} | {Isbn} | {Category} | {Amount}";

    }
}