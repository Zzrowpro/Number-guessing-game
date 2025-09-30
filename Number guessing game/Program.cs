

using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;

//Main
class Program
{
    static int guess;
    //Entry Point
    static void Main()
    {
        bool running = true;
        // Main loop to allow restarting the game
        while (running)
        {
            RunGame();
            Console.WriteLine("\nPress 'R' to restart, or any other key to quit.");
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key != ConsoleKey.R)
            {
                running = false;
            }

            Console.Clear();
        }

        Console.WriteLine("Exiting program...");
    }
    //Methods     
    static void print(string message)
    {
        Console.WriteLine(message);
    }
    static void clear()
    {
        Console.Clear();
    }
    static void wait()
    {
        Thread.Sleep(2000);
    }
    //Game Logic
    static void RunGame()
    {
        Random random = new Random();
        int a = random.Next(1, 11);
        print("Welcome to the number guessing game!");
        wait();
        clear();
        print("Guess a number between 1 and 10: ");
        while (!int.TryParse(Console.ReadLine(), out guess) || guess < 1 || guess > 10)
        {
            print("Invalid input. Please enter a number between 1 and 10: ");
        }
        clear();
        if (guess == a)
        {
            print("Congratulations! You guessed the correct number!");
        }
        else
        {
            print($"Sorry, the correct number was {a}. Better luck next time!");
        }
    }
}


