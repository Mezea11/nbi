class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Insert which floor you would like to visit: ");

        int input = Convert.ToInt32(Console.ReadLine());

        int real = 0;
        int shown = 0;

        while (shown < input)
        {
            real++;
            string realStr = real.ToString();
            if (realStr.EndsWith("4") || realStr.EndsWith("13"))
            {
                continue; // skips an iteration
            }

            shown++;
        }

        Console.WriteLine("The floor you have want to visit is " + real);
    }
}