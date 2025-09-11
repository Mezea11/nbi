    class Program
    {

        public static void Main(string[] args)
        {
            // Wardrobe system
            // - Kunna lägga in kläder
            // - Kunna ta ut kläder
            // - Se alla kläder

            int max_capacity = 64;
            string[] clothes = new string[max_capacity];
            string[] categories = new string[max_capacity];
            string[] hangers = new string[max_capacity];
            string[] shelves = new string[max_capacity];


            int clothes_count = 0;

            bool running = true;

            while(running)
            {
            
                Console.WriteLine("1. Add new shirt");
                Console.WriteLine("2. Add new shoes");
                Console.WriteLine("3. Display hangers");
                Console.WriteLine("4. Display contents of Wardrobe.");

                string input = Console.ReadLine();
                
                if(input == "1")
                {
                    Console.WriteLine("Enter which article of clothing you would like to add...");
                    input = Console.ReadLine();
                    clothes[clothes_count] = input;
                    categories[clothes_count] = "shirt";
                    hangers[clothes_count] = input;
                    clothes_count += 1;
                }
                if(input == "2")
                {
                    Console.WriteLine("Enter which article of clothing you would like to add...");
                    input = Console.ReadLine();
                    clothes[clothes_count] = input;
                    categories[clothes_count] = "shoes";
                    clothes_count += 1;
                }
            if (input == "3")
            {
                Console.WriteLine("\nThese are the clothing items on your hangers: \n");
                for (int i = 0; i < hangers.Length; i++)
                {
                    if (hangers[i] != null && hangers[i] != "")
                    {
                        Console.WriteLine($"{i + 1}. {hangers[i]}");
                    }
                }
                Console.WriteLine("");
                }
            else if (input == "4")
            {
                for (int i = 0; i < max_capacity; i += 1)
                {
                    if (clothes[i] != null && clothes[i] != "") // null == att vi saknar en string i en array
                    {
                        Console.WriteLine(clothes[i]);
                    }
                }
            }
            }

        }

    }