using System.Text;
using ConsoleTables;
using System.Text.RegularExpressions;

namespace RIS
{
    /// <summary>
    /// UI creator class, handle UI and input validation
    /// </summary>
    class UI
    {
        public static string TakeString(string fieldname)
        {
            string? input;
            do
            {
                Console.WriteLine($"Enter {fieldname}:❓");
                input = Console.ReadLine();
                // Trim the input string before checking if it's empty
                input = input?.Trim();
            } while (string.IsNullOrEmpty(input));

            return input;
        }

        public static int TakeInt(string fieldName, int? minimum = null, int? maximum = null)
        {
            int number;
            string? input;
            bool isValidInput;

            do
            {
                Console.WriteLine($"Enter {fieldName}:❓");
                input = Console.ReadLine();

                // Attempt to parse the input string to an integer
                isValidInput = int.TryParse(input, out number);

                // Check if the parsed number is within the specified range, if any
                if (isValidInput && minimum.HasValue && number < minimum.Value)
                {
                    Console.WriteLine($"\u001B[31mInvalid input, {fieldName} should not smaller than {minimum.Value}.\u001b[0m");
                    isValidInput = false;
                }
                if (isValidInput && maximum.HasValue && number > maximum.Value)
                {
                    Console.WriteLine($"\u001B[31mInvalid input, {fieldName} should not greater than {maximum.Value}.\u001b[0m");
                    isValidInput = false;
                }

            } while (!isValidInput);

            return number;
        }

        public static string TakeEmail()
        {
            string? input;
            // Define the regex pattern for validating an email
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            Regex emailRegex = new Regex(emailPattern);

            do
            {
                Console.WriteLine("Enter email:❓");
                input = Console.ReadLine();

                // Check if the input matches the regex pattern
            } while (string.IsNullOrEmpty(input) || !emailRegex.IsMatch(input));

            return input;
        }

        public static string TakePhonenumber()
        {
            string? input;
            // Define the regex pattern for validating an 11-digit phone number
            string phonePattern = @"^\d{11}$";
            Regex phoneRegex = new Regex(phonePattern);

            do
            {
                Console.WriteLine("Enter phone number (11 digits):❓");
                input = Console.ReadLine();

            } while (string.IsNullOrEmpty(input) || !phoneRegex.IsMatch(input));

            return input;
        }

        public static int PrintMenu(string title, List<string> options)
        {
            PrintTitle(title);

            Console.WriteLine("\nUse ⬆️  and ⬇️  to navigate, press \u001b[32mEnter/Return\u001b[0m to select,");

            (int left, int top) = Console.GetCursorPosition();
            var selectedOption = 0;
            var decorator = "✅ \u001b[32m";
            ConsoleKeyInfo key;

            while (true)
            {
                Console.SetCursorPosition(left, top);

                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{(selectedOption == i ? decorator : "   ")}{options[i]}\u001b[0m");
                }

                key = Console.ReadKey(false);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedOption = selectedOption == 0 ? options.Count - 1 : selectedOption - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedOption = selectedOption == options.Count - 1 ? 0 : selectedOption + 1;
                        break;

                    case ConsoleKey.Enter:
                        return selectedOption; // Return the index of the selected option
                }
            }
        }

        public static void PrintTitle(string title)
        {
            Console.Clear();
            Console.OutputEncoding = Encoding.UTF8;
            // Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(title);
            Console.ResetColor();
        }

        public static int PrintKitchenMenu(string title, List<string> options, ConsoleTable reservationsTable)
        {
            PrintTitle(title);

            // Print orders table
            Console.WriteLine();
            Console.WriteLine($"Order ({reservationsTable.Rows.Count()})");

            reservationsTable.Write(Format.MarkDown);

            // Print instructions
            Console.WriteLine("\nUse ⬆️  and ⬇️  to navigate, press \u001b[32mEnter/Return\u001b[0m to select,");

            (int left, int top) = Console.GetCursorPosition();
            var selectedOption = 0;
            var decorator = "✅ \u001b[32m";
            ConsoleKeyInfo key;

            while (true)
            {
                Console.SetCursorPosition(left, top);

                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{(selectedOption == i ? decorator : "   ")}{options[i]}\u001b[0m");
                }

                key = Console.ReadKey(false);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedOption = selectedOption == 0 ? options.Count - 1 : selectedOption - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedOption = selectedOption == options.Count - 1 ? 0 : selectedOption + 1;
                        break;

                    case ConsoleKey.Enter:
                        return selectedOption; // Return the index of the selected option
                }
            }
        }
        
        public static int PrintReservationsMenu(string title, List<string> options, ConsoleTable reservationsTable)
        {
            PrintTitle(title);

            // Print orders table
            Console.WriteLine();
            Console.WriteLine($"Reservations ({reservationsTable.Rows.Count()})");

            reservationsTable.Write(Format.MarkDown);

            // Print instructions
            Console.WriteLine("\nUse ⬆️  and ⬇️  to navigate, press \u001b[32mEnter/Return\u001b[0m to select,");

            (int left, int top) = Console.GetCursorPosition();
            var selectedOption = 0;
            var decorator = "✅ \u001b[32m";
            ConsoleKeyInfo key;

            while (true)
            {
                Console.SetCursorPosition(left, top);

                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{(selectedOption == i ? decorator : "   ")}{options[i]}\u001b[0m");
                }

                key = Console.ReadKey(false);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedOption = selectedOption == 0 ? options.Count - 1 : selectedOption - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedOption = selectedOption == options.Count - 1 ? 0 : selectedOption + 1;
                        break;

                    case ConsoleKey.Enter:
                        return selectedOption; // Return the index of the selected option
                }
            }
        }
        public static void PrintInstructions()
        {
            Console.WriteLine("[\u001b[32mA\u001b[0m] Add Menu Item");
            Console.WriteLine("[\u001b[32mM\u001b[0m] Modify Quantity");
            Console.WriteLine("[\u001b[32mR\u001b[0m] Remove Menu Item");
            Console.WriteLine("[\u001b[32mC\u001b[0m] Confirm Order");
        }
    }
}