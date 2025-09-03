using System;
using System.ComponentModel;
using System.Numerics;

class Program
{
    static void Main(string[] args)
    {

        // Bygg tabell, 64 rutor på schackbräda
        const int totalSquares = 64;
        // Antal riskorn per ruta börjar på 1, enligt uppgift
        BigInteger grainsOnCurrentSquare = 1;
        // Totalt antal riskorn börjar på 0
        BigInteger totalGrains = 0;

        Console.WriteLine("Square\tGrains on square\tTotal grains");

        // Loopa igenom varje ruta, kolla om rutor är mindre än eller lika med totalt antal rutor, annars itererar den vidare till maxantal
        for (int square = 1; square <= totalSquares; square++)
        {
            // Lägg till antal riskorn på schackrutan
            totalGrains += grainsOnCurrentSquare;

            // Skriv ut antal riskorn: Antal rutor, Antal per ruta, Totalt antal
            Console.WriteLine($"{square}\t{grainsOnCurrentSquare}\t{totalGrains}");

            // Multiplicera föregående antal riskorn per ruta med 2 per iteration upp till 64
            grainsOnCurrentSquare *= 2;
        }

        Console.WriteLine("\nTotal grains on the chessboard: " + totalGrains);

        Console.WriteLine("Insert the amount of rice grains you have: ");
        Console.ReadLine();

        int s = Convert.ToInt32(Console.ReadLine());

        if (s == grainsOnCurrentSquare)
        {
            Console.WriteLine($"You have entered the exact amount of grains that would place you on: {grainsOnCurrentSquare}");
        }
        else if (s < grainsOnCurrentSquare)
        {

        }
    }
}
