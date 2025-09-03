class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Hangman game.");

        bool running = true;

        while (running)
        {
            Console.WriteLine("Select between two options:");
            Console.WriteLine("1. Play game");
            Console.WriteLine("2. Exit game");

             string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    StartGame();
                    break;

                case "2":
                    Console.WriteLine("Exiting..");
                    running = false;
                    break;
                default:
                Console.WriteLine("Invalid choice.");
                break;
            }
        }
    }

    private static void StartGame()
    {
        Console.Clear();
        Console.WriteLine("Welcome to the Hangman Game.");

        string word = "";

        while (true)
        {
            Console.WriteLine("Insert your word (max 10 letters): ");
            word = Console.ReadLine().ToLower();

            if (word.Length <= 10)
            {
                Console.Clear();
                Console.WriteLine("The inserted word is approved.");
            }
            else if (word.Length >= 11 && word.Length < 0)
            {
                Console.WriteLine("The entered word is too long or too short, please try again:");
            }

            char[] wordChars = word.ToCharArray();
            char[] displayChars = new string('_', word.Length).ToCharArray();
            List<char> guessedLetters = new List<char>();
            int lives = 10;

            while (lives > 0)
            {
                Console.WriteLine("\nWord: " + new string(displayChars));
                Console.WriteLine("Lives left: " + lives);
                Console.Write("Guess a letter: ");

                string input = Console.ReadLine().ToLower();

                if (string.IsNullOrEmpty(input)) continue;
                {
                    char guess = input[0];

                    if (guessedLetters.Contains(guess))
                    {
                        Console.WriteLine("You've already guessed that letter");
                        continue;
                    }

                    if (input.Length > 1)
                    {
                        Console.WriteLine("Please only insert one character at a time.");
                        continue;
                    }

                    if (char.IsDigit(input[0]))
                    {
                        Console.WriteLine("Please do not insert numbers.");
                        continue;
                    }

                    guessedLetters.Add(guess);

                    bool found = false;

                    for (int i = 0; i < wordChars.Length; i++)
                    {
                        if (wordChars[i] == guess)
                        {
                            displayChars[i] = guess;
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("Wrong guess!");
                        lives--;
                    }

                    else
                    {
                        Console.WriteLine("Correct guess!");
                    }

                    if (new string(displayChars) == word)
                    {
                        Console.WriteLine($"\n You guessed the word: {word}");
                        return;
                    }

                    if (lives <= 0)
                    {
                        Console.WriteLine($"\nGame over! The word was: {word}");
                        return;
                    }

                }
            }
        } 
    }
}