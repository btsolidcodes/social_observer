using System;
using System.Globalization;

namespace SC.SocialObserver.Scheduler.Service.Utils
{
    /// <summary>
    /// The class that holds the first menu options.
    /// </summary>
    public class Menu
    {
        /// <summary>
        /// The method for selecting the current culture.
        /// </summary>
        /// <returns>A <see cref="string"/> for the result of the process.</returns>
        public static string SelectCulture()
        {
            Console.ForegroundColor = ConsoleColor.Red;

            string culture = string.Empty;

            while (string.IsNullOrWhiteSpace(culture))
            {
                Console.WriteLine("\n");
                Console.WriteLine("Selecione uma cultura (pressione 1 ou 2 e Enter):");
                Console.WriteLine("1: pt-BR");
                Console.WriteLine("2: en-US");

                if (int.TryParse(Console.ReadLine(), out var readCulture))
                {
                    if (readCulture == 1)
                        culture = "pt-BR";
                    else if (readCulture == 2)
                        culture = "en-US";

                    CultureInfo.CurrentCulture = new CultureInfo(culture);
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n");
            if (culture == "pt-BR")
                Console.WriteLine($"Cultura selecionada: {CultureInfo.CurrentCulture}.");
            else
                Console.WriteLine($"Selected culture: {CultureInfo.CurrentCulture}.");

            return culture;
        }

        /// <summary>
        /// The method for entering the username.
        /// </summary>
        /// <returns>A <see cref="string"/> for the result of the process.</returns>
        public static string EnterUserName()
        {
            Console.ForegroundColor = ConsoleColor.Red;

            string userName = string.Empty;

            while (string.IsNullOrWhiteSpace(userName))
            {
                Console.WriteLine("\n");
                if (CultureInfo.CurrentCulture.Name == "pt-BR")
                    Console.WriteLine("Digite o seu nome de usuário:");
                else
                    Console.WriteLine("Enter your username:");
                userName = Console.ReadLine();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n");
            if (CultureInfo.CurrentCulture.Name == "pt-BR")
                Console.WriteLine($"Nome de usuário: {userName}.");
            else
                Console.WriteLine($"UserName: {userName}.");

            return userName;
        }

        /// <summary>
        /// The method for entering the user's password.
        /// </summary>
        /// <returns>A <see cref="string"/> for the result of the process.</returns>
        public static string EnterPassword()
        {
            Console.ForegroundColor = ConsoleColor.Red;

            string password = string.Empty;

            while (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("\n");
                if (CultureInfo.CurrentCulture.Name == "pt-BR")
                    Console.WriteLine("Digite a sua password:");
                else
                    Console.WriteLine("Enter your password:");
                ConsoleKeyInfo keyInfo = new();

                while (keyInfo.Key != ConsoleKey.Enter)
                {
                    keyInfo = Console.ReadKey(intercept: true);

                    if (keyInfo.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        password = password[..^1];
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(keyInfo.KeyChar))
                    {
                        password += keyInfo.KeyChar;
                        Console.Write("*");
                    }
                }
            }

            return password;
        }
    }
}
