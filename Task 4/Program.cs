using System.Numerics;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create object using default constructor
            Console.WriteLine("Creating Player 1 with Default Constructor");
            Player player1 = new Player();

            // Print values of player1
            Console.WriteLine($"Player Name: {player1.playerName}");
            Console.WriteLine($"Level: {player1.level}");
            Console.WriteLine($"Health: {player1.health}");

            Console.WriteLine("\nCreating Player 2 with Parameterized Constructor");
            // Create object using parameterized constructor
            Player player2 = new Player("Warrior", 10, 100);

            // Print values of player2
            Console.WriteLine($"Player Name: {player2.playerName}");
            Console.WriteLine($"Level: {player2.level}");
            Console.WriteLine($"Health: {player2.health}");
        }
    }
}
