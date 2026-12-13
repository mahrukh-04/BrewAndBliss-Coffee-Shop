
using BrewAndBliss.ConsoleUI;
using System;
using System.Windows.Forms;

namespace BrewAndBliss
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Console.WriteLine("================================");
            Console.WriteLine("       BREW & BLISS");
            Console.WriteLine("================================");
            Console.WriteLine("1. Console Application");
            Console.WriteLine("2. GUI Application");
            Console.Write("\nChoose your mode: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                ConsoleApp app = new ConsoleApp();
                app.Run();
            }
            else if (choice == "2")
            {
                ApplicationConfiguration.Initialize();
                Application.Run(new LoginForm());
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
    }
}
